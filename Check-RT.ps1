# Read-only Windows 11 check. Start after connecting the virtual controller.
if (-not ('TriggerPairProbe' -as [type])) {
    Add-Type -TypeDefinition @'
using System.Runtime.InteropServices;
public static class TriggerPairProbe {
    [StructLayout(LayoutKind.Explicit, Size = 16)]
    public struct State {
        [FieldOffset(6)] public byte LeftTrigger;
        [FieldOffset(7)] public byte RightTrigger;
    }
    [DllImport("xinput1_4.dll", ExactSpelling = true)]
    private static extern uint XInputGetState(uint index, out State state);
    public static string Read(uint index) {
        State state;
        return XInputGetState(index, out state) == 0 ? "LT=" + state.LeftTrigger + "/255 RT=" + state.RightTrigger + "/255" : null;
    }
}
'@
}
Write-Host 'XInput 1.4 | Hold and release your key. Ctrl+C to exit.'
$last = ''
while ($true) {
    $values = foreach ($slot in 0..3) {
        $pair = [TriggerPairProbe]::Read($slot)
        if ($pair) { "Pad $($slot + 1) $pair" }
    }
    $line = if ($values) { $values -join ' | ' } else { 'No XInput controllers' }
    if ($line -ne $last) { Write-Host $line; $last = $line }
    Start-Sleep -Milliseconds 80
}
