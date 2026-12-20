using GTA6Drone.Core;

Console.WriteLine("GTA 6 Drone - Xbox Controller Diagnostic");
Console.WriteLine("----------------------------------------");
Console.WriteLine("Connect your Xbox controller, then press any button or move a stick.");
Console.WriteLine("Press Ctrl+C to exit.");
Console.WriteLine();

while (true)
{
    var found = false;

    for (var userIndex = 0; userIndex < 4; userIndex++)
    {
        if (!WindowsXInputBackend.TryGetState(userIndex, out var state))
            continue;

        found = true;
        var droneInput = GamepadInputMapper.Map(state);

        Console.WriteLine(
            $"Controller {userIndex}: " +
            $"Left X={state.LeftStickX,6:F2}  Left Y={state.LeftStickY,6:F2}  " +
            $"Right X={state.RightStickX,6:F2}  " +
            $"LT={state.LeftTrigger,5:F2}  RT={state.RightTrigger,5:F2}  " +
            $"Drone pitch={droneInput.Pitch,6:F2}  roll={droneInput.Roll,6:F2}  " +
            $"yaw={droneInput.Yaw,6:F2}  throttle={droneInput.Throttle,6:F2}");
    }

    if (!found)
        Console.WriteLine("No XInput controller detected yet. Checking again...");

    await Task.Delay(500);
}
