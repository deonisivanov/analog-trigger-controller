# Analog Trigger Controller

Hold a keyboard key to press the right or left trigger of a virtual Xbox 360 controller at a fixed strength. For example, set **W** to **35%** and the right trigger sends **89 out of 255**. Move the slider while holding W to adjust the signal in real time. Release W to return to zero.

**[Download for Windows 11 x64 (ZIP)](https://github.com/deonisivanov/analog-trigger-controller/releases/latest/download/AnalogTriggerController-win-x64.zip)** · [Standalone EXE](https://github.com/deonisivanov/analog-trigger-controller/releases/latest/download/AnalogTriggerController.exe) · [All releases](https://github.com/deonisivanov/analog-trigger-controller/releases)

The ZIP includes the app, this guide, an optional XInput test script, the EXE checksum and license notices. To play, you only need the EXE and the ViGEmBus driver. The app includes .NET 10 and runs without Steam, Visual Studio or a physical controller.

## 1. Install the driver once

Skip this step if **ViGEmBus 1.22.0** is already installed.

> [ViGEmBus has reached end of life](https://docs.nefarius.at/projects/ViGEm/End-of-Life/). This app requires the kernel driver to create a virtual controller. Future Windows updates may affect compatibility. If you prefer to avoid unsupported drivers, do not install ViGEmBus.

1. Open the [official ViGEmBus 1.22.0 release](https://github.com/nefarius/ViGEmBus/releases/tag/v1.22.0).
2. Under **Assets**, download [ViGEmBus_1.22.0_x64_x86_arm64.exe](https://github.com/nefarius/ViGEmBus/releases/download/v1.22.0/ViGEmBus_1.22.0_x64_x86_arm64.exe).
3. Run the installer, approve the administrator prompt and follow the setup wizard. Restart Windows if prompted.
4. The driver has no window to open. The virtual gamepad appears when you click **Connect Controller** in the app.

To check the installation, press **Win + X**, open **Device Manager** and choose **View → Devices by connection**. Look for **Nefarius Virtual Gamepad Emulation Bus** without a warning icon. See the [driver installation guide](https://docs.nefarius.at/projects/ViGEm/How-to-Install/) for troubleshooting.

## 2. Run the app

1. Close the game. Download the ZIP above, right-click it and select **Extract All**. The **Source code** archives on GitHub are for building the app yourself.
2. Open the extracted folder and run **AnalogTriggerController.exe**. The EXE is unsigned. If Windows displays a warning, verify the download source and [check the checksum](#verify-the-exe). Keep Windows security protections enabled.
3. Click **Connect Controller**. Wait for the green **Connected** indicator.
4. Keep **Right trigger (RT)** selected and the slider at **50%**. Hold **F**. The upper-right corner should show **RT 128 / 255**.
5. Keep holding F and drag the slider to **75%**. The value should change to **191**. Release F and confirm it returns to **0**.
6. Minimize the app and start the game. Enable gamepad input and bind the selected trigger to the action you want.

### Controls

| Control | How it works |
| --- | --- |
| Right trigger (RT) / Left trigger (LT) | Select the trigger above the slider. Switching while holding the key releases the previous trigger before applying the current strength to the new one. |
| Slider | Set strength from 0% to 100% in 1% steps. At 0%, pressing the key sends no throttle. |
| Hold key | Click the key name, then press and release a new key. Press Esc to cancel. |
| Disconnect Controller | Release both triggers and disconnect the virtual gamepad. Closing the window does the same. |

Settings reset when you exit. The key stays active in the background, including while you type in other apps. Disconnect the controller when you finish playing.

### Example: use W for 35% throttle

1. Select **RT**, set the slider to **35%**, click the button next to **Hold key** and press **W**.
2. In the game, bind the accelerator to **RT**. Remove the full-throttle keyboard binding for **W**, or choose a free key in the app.
3. Try accelerating. You can keep steering with the keyboard if the game supports simultaneous keyboard and gamepad input.

The app leaves the original keystroke available to the game. If you keep both bindings, the game receives W and the analog RT signal together. Some games give the full-throttle keyboard command priority. The slider controls trigger position, while the game determines how that translates into acceleration.

## 3. Check what Windows receives

The app displays the value it sent. Use either method below to check the controller signal independently.

**Windows control panel.** After connecting, press **Win + R**, type `joy.cpl` and press Enter. Select the Xbox 360 controller and open **Properties**. Hold and release your key. An axis should move and return to its starting position. This panel may show both triggers on a shared axis.

**Separate LT and RT values.** If your Windows policy allows PowerShell scripts, open PowerShell in the extracted ZIP folder and run

```powershell
.\Check-RT.ps1
```

The script reads all four [XInput 1.4](https://learn.microsoft.com/en-us/windows/win32/api/xinput/nf-xinput-xinputgetstate) slots and prints changes. At 50% on RT, pressing and releasing the key should produce the following sequence. Your controller number may differ.

```text
Pad 1 LT=0/255 RT=0/255
Pad 1 LT=0/255 RT=128/255
Pad 1 LT=0/255 RT=0/255
```

Switch to LT and repeat. Only LT should change. Press **Ctrl + C** to exit. If scripts are restricted, use `joy.cpl`.

## Troubleshooting

| Symptom | What to try |
| --- | --- |
| Connect Controller displays an error | Check ViGEmBus in Device Manager. Close other controller emulators and reconnect. If the problem persists, save the full error message. |
| Connected, but the value stays at zero | Set the slider to 50%. Check **Hold key**. Release the key after assigning it, then press it again. |
| Windows detects the trigger, but the game does not | Connect before starting the game. Check the active gamepad and the RT or LT binding. Try 100% first, then check the trigger dead zone. |
| The car always accelerates at full throttle | Remove the duplicate keyboard binding in the game. Check that the accelerator uses an analog axis. |
| The game keeps switching input devices | Check whether the game supports simultaneous input. Some games switch to whichever device was used last. |

Some games restrict virtual controllers. Follow the rules of the game you play. The app cannot detect whether an individual game accepted the input.

## Verify the EXE

Open PowerShell in the folder containing the EXE and run

```powershell
Get-FileHash .\AnalogTriggerController.exe -Algorithm SHA256
```

Compare the hash against **SHA256.txt** from the same GitHub release. If the values differ, do not run the file. Download it again from the release page.

## Build from source

1. Install the [.NET 10 SDK for Windows x64](https://dotnet.microsoft.com/download/dotnet/10.0). The first build needs access to NuGet.
2. Choose **Code → Download ZIP** on GitHub and extract the archive.
3. Open the folder containing **Build.cmd** and double-click it. The script runs the tests and creates a single self-contained executable at **dist/AnalogTriggerController.exe**.

To build manually, run these commands from the same folder.

```powershell
dotnet run --project Tests -c Release
dotnet publish App -c Release -r win-x64 --self-contained true -o dist
```

The tests cover all 101 slider positions, release, repeated presses and the order of writes when switching triggers. Testing the driver and game requires Windows 11. The app calculates the trigger value as 255 × percentage / 100, rounding halves up.

| Strength | 0% | 10% | 25% | 50% | 75% | 100% |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Trigger value | 0 | 26 | 64 | 128 | 191 | 255 |

## Uninstall

Close the app and delete its folder. If no other programs depend on ViGEmBus, you can remove it separately under **Settings → Apps → Installed apps**.

## License

The app is available under the [MIT License](LICENSE.txt). It includes [Nefarius.ViGEm.Client 1.21.256](https://www.nuget.org/packages/Nefarius.ViGEm.Client/1.21.256). See the Licenses folder for dependency notices. The driver is distributed separately by its developer.
