using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Nefarius.ViGEm.Client;
using Nefarius.ViGEm.Client.Targets;
using Nefarius.ViGEm.Client.Targets.Xbox360;

internal sealed class Program : Window
{
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int virtualKey);

    private readonly DispatcherTimer timer = new(DispatcherPriority.Input)
    {
        Interval = TimeSpan.FromMilliseconds(8)
    };
    private readonly Slider strength = new()
    {
        Minimum = 0, Maximum = 100, Value = 50, TickFrequency = 1,
        SmallChange = 1, LargeChange = 10, IsSnapToTickEnabled = true,
        IsMoveToPointEnabled = true, Margin = new Thickness(0, 4, 0, 10)
    };
    private readonly TextBlock percent = Label("50%", 21);
    private readonly TextBlock output = Label("RT   0 / 255", 14);
    private readonly TextBlock status = Label("Disconnected", 13);
    private readonly Button bind = ActionButton("F");
    private readonly Button connect = ActionButton("Connect Controller");
    private readonly Button disconnect = ActionButton("Disconnect Controller");
    private ViGEmClient? client;
    private IXbox360Controller? pad;
    private Key key = Key.F;
    private bool capturing;
    private bool waitForRelease;
    private TriggerRoute route = new();
    private readonly ComboBox target = new()
    {
        ItemsSource = new[] { "Right trigger (RT)", "Left trigger (LT)" },
        SelectedIndex = 0, Width = 166, Height = 30,
        HorizontalAlignment = HorizontalAlignment.Left,
        VerticalContentAlignment = VerticalAlignment.Center,
        Foreground = Brushes.Black, IsTextSearchEnabled = false
    };
    private bool IsLeftTrigger => target.SelectedIndex == 1;
    private string Axis => IsLeftTrigger ? "LT" : "RT";

    [STAThread]
    public static void Main()
    {
        var app = new Application();
        var window = new Program();
        try { app.Run(window); }
        finally { window.Disconnect(); }
    }

    private static TextBlock Label(string text, double size) => new()
    {
        Text = text, FontSize = size, VerticalAlignment = VerticalAlignment.Center
    };

    private static Button ActionButton(string caption) => new()
    {
        Content = caption, Height = 32, FontWeight = FontWeights.SemiBold,
        Background = Brushes.LightSteelBlue, Foreground = Brushes.Black,
        BorderThickness = new Thickness(0), Cursor = Cursors.Hand
    };

    private static Grid Row(UIElement left, FrameworkElement right)
    {
        var row = new Grid();
        row.Children.Add(left);
        right.HorizontalAlignment = HorizontalAlignment.Right;
        row.Children.Add(right);
        return row;
    }

    private Program()
    {
        Title = "Analog Trigger Controller";
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Width = 360;
        SizeToContent = SizeToContent.Height;
        ResizeMode = ResizeMode.CanMinimize;
        Background = new SolidColorBrush(Color.FromRgb(22, 27, 38));
        Foreground = Brushes.WhiteSmoke;
        FontFamily = new FontFamily("Segoe UI");
        FontSize = 14;

        percent.Foreground = Brushes.Aquamarine;
        percent.FontWeight = FontWeights.SemiBold;
        bind.Width = 140;
        bind.ToolTip = "Click to change the key. Press Esc to cancel.";
        connect.Background = Brushes.Aquamarine;
        connect.FontSize = disconnect.FontSize = 12;
        disconnect.IsEnabled = false;
        var actions = new Grid { Margin = new Thickness(0, 10, 0, 7) };
        actions.ColumnDefinitions.Add(new ColumnDefinition());
        actions.ColumnDefinitions.Add(new ColumnDefinition());
        connect.Margin = new Thickness(0, 0, 4, 0);
        disconnect.Margin = new Thickness(4, 0, 0, 0);
        Grid.SetColumn(disconnect, 1);
        actions.Children.Add(connect);
        actions.Children.Add(disconnect);
        var hint = Label("No input? Enable gamepad controls and bind RT.", 12);
        hint.Foreground = Brushes.LightSteelBlue;
        hint.TextWrapping = TextWrapping.Wrap;
        var panel = new StackPanel { Margin = new Thickness(18, 12, 18, 12) };
        panel.Children.Add(Row(status, output));
        var heading = Row(target, percent);
        heading.Margin = new Thickness(0, 9, 0, 0);
        panel.Children.Add(heading);
        panel.Children.Add(strength);
        panel.Children.Add(Row(Label("Hold key", 14), bind));
        panel.Children.Add(actions);
        panel.Children.Add(hint);
        Content = panel;

        target.SelectionChanged += (_, _) =>
        {
            hint.Text = $"No input? Enable gamepad controls and bind {Axis}.";
            output.Text = $"{Axis}   0 / 255";
            if (capturing) SetCapture(false);
            else UpdateTrigger();
        };
        timer.Tick += (_, _) => UpdateTrigger();
        strength.ValueChanged += (_, _) =>
        {
            percent.Text = $"{strength.Value:0}%";
            UpdateTrigger();
        };
        bind.Click += (_, _) => SetCapture(!capturing);
        PreviewKeyDown += CaptureKey;
        Deactivated += (_, _) => { if (capturing) SetCapture(false); };
        connect.Click += (_, _) =>
        {
            if (capturing) SetCapture(false);
            Connect();
        };
        disconnect.Click += (_, _) =>
        {
            if (capturing) SetCapture(false);
            Disconnect();
        };
        Closed += (_, _) => Disconnect();
    }

    private void SetCapture(bool active)
    {
        capturing = active;
        waitForRelease = true;
        bind.Content = active ? "Press a key…" : key.ToString();
        UpdateTrigger();
    }

    private void CaptureKey(object sender, KeyEventArgs e)
    {
        var choice = e.Key == Key.System ? e.SystemKey : e.Key;
        if (choice == Key.F4 && Keyboard.Modifiers.HasFlag(ModifierKeys.Alt)) return;
        if (!capturing)
        {
            // Only prevent this window's controls from acting on the trigger key.
            if (pad != null && choice == key) e.Handled = true;
            return;
        }
        e.Handled = true;
        if (e.IsRepeat || KeyInterop.VirtualKeyFromKey(choice) == 0) return;
        if (choice != Key.Escape) key = choice;
        SetCapture(false);
        Keyboard.ClearFocus();
    }

    private void Connect()
    {
        try
        {
            client = new ViGEmClient();
            pad = client.CreateXbox360Controller();
            pad.AutoSubmitReport = true;
            pad.Connect();
            pad.SetSliderValue(Xbox360Slider.RightTrigger, 0);
            pad.SetSliderValue(Xbox360Slider.LeftTrigger, 0);
            status.Text = "Connected";
            status.Foreground = Brushes.Aquamarine;
            connect.IsEnabled = false;
            disconnect.IsEnabled = true;
            waitForRelease = false;
            timer.Start();
        }
        catch (Exception error) { ReportFailure(error); }
    }

    private void UpdateTrigger()
    {
        if (pad == null) return;
        bool down = GetAsyncKeyState(KeyInterop.VirtualKeyFromKey(key)) < 0;
        if (!down) waitForRelease = false;
        byte value = Trigger.Value((int)strength.Value, down && !capturing && !waitForRelease);
        try
        {
            route.Update(IsLeftTrigger, value, Send);
        }
        catch (Exception error) { ReportFailure(error); }
    }

    private void Send(bool left, byte value)
    {
        pad!.SetSliderValue(left ? Xbox360Slider.LeftTrigger : Xbox360Slider.RightTrigger, value);
        output.Text = $"{Axis}   {value} / 255";
    }

    private void ReportFailure(Exception error)
    {
        Disconnect();
        MessageBox.Show(this,
            "The virtual Xbox 360 controller is unavailable. Check that ViGEmBus is installed and running, then reconnect.\n\n" +
            error.GetType().Name + " — " + error.Message,
            Title, MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private void Disconnect()
    {
        timer.Stop();
        // Attempt each cleanup step even if the driver has disappeared.
        try { pad?.SetSliderValue(Xbox360Slider.RightTrigger, 0); } catch (Exception) { }
        try { pad?.SetSliderValue(Xbox360Slider.LeftTrigger, 0); } catch (Exception) { }
        try { pad?.Disconnect(); } catch (Exception) { }
        try { client?.Dispose(); } catch (Exception) { }
        pad = null;
        client = null;
        route = new TriggerRoute();
        output.Text = $"{Axis}   0 / 255";
        status.Text = "Disconnected";
        status.Foreground = Brushes.WhiteSmoke;
        connect.IsEnabled = true;
        disconnect.IsEnabled = false;
    }
}
