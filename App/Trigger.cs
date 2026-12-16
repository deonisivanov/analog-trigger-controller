public static class Trigger
{
    public static byte Value(int percent, bool held)
    {
        if (!held || percent <= 0) return 0;
        if (percent >= 100) return 255;
        // Adding half the divisor rounds ties upward before integer division.
        return (byte)((percent * 255 + 50) / 100);
    }
}

public sealed class TriggerRoute
{
    private bool lastLeft;
    private byte lastValue;

    public void Update(bool left, byte value, System.Action<bool, byte> write)
    {
        if (left != lastLeft && lastValue != 0)
        {
            // Release the old axis before moving a held press to the other one.
            write(lastLeft, 0);
            lastValue = 0;
        }
        if (value != lastValue) write(left, value);
        lastLeft = left;
        lastValue = value;
    }
}
