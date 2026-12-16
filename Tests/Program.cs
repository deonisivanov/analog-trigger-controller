using System;

static void Check(int percent, bool held, int expected)
{
    byte actual = Trigger.Value(percent, held);
    if (actual != expected)
        throw new Exception($"{percent}% held={held} expected {expected}, got {actual}");
}

for (int p = 0; p <= 100; p++)
{
    Check(p, true, (int)Math.Round(p * 2.55m, MidpointRounding.AwayFromZero));
    Check(p, false, 0);
}

Check(25, false, 0);
Check(25, true, 64);
Check(100, true, 255);
Check(30, true, 77);
Check(30, false, 0);
Check(50, false, 0);
Check(50, true, 128);
Check(50, false, 0);
Check(int.MinValue, true, 0);
Check(int.MaxValue, true, 255);
Console.WriteLine("Passed all 101 percentages, held changes, release, re-press and bounds.");

var route = new TriggerRoute();
var writes = new System.Collections.Generic.List<(bool Left, byte Value)>();
void Record(bool left, byte value) => writes.Add((left, value));
route.Update(false, 128, Record);
route.Update(true, 128, Record);
route.Update(true, 128, Record);
route.Update(true, 191, Record);
route.Update(false, 191, Record);
route.Update(false, 0, Record);
route.Update(true, 0, Record);
route.Update(true, 255, Record);
route.Update(true, 0, Record);
(bool, byte)[] expectedWrites = {
    (false,128), (false,0), (true,128), (true,191),
    (true,0), (false,191), (false,0), (true,255), (true,0)
};
if (!System.Linq.Enumerable.SequenceEqual(writes, expectedWrites))
    throw new Exception("Unexpected trigger order: " + string.Join(", ", writes));
Console.WriteLine("Passed RT/LT switching, neutral before transfer, same-value hold and release.");
