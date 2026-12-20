using System.Numerics;
using GTA6Drone.Core;

Console.WriteLine("GTA 6 Drone - Xbox Controller Flight Simulator");
Console.WriteLine("----------------------------------------------");
Console.WriteLine("Move the sticks and use LT/RT to control the simulated drone.");
Console.WriteLine("Left stick: forward/back and strafe | Right stick X: turn");
Console.WriteLine("LT: descend | RT: ascend | Press Ctrl+C to exit.");
Console.WriteLine();
Console.WriteLine("This is a standalone physics test; it does not connect to GTA 6.");

var drone = new DroneFlightController();
drone.Launch(Vector3.Zero);

while (true)
{
    var found = false;

    for (var userIndex = 0; userIndex < 4; userIndex++)
    {
        if (!WindowsXInputBackend.TryGetState(userIndex, out var gamepad))
            continue;

        found = true;
        var input = GamepadInputMapper.Map(gamepad);
        var state = drone.Update(input, 0.05f);

        Console.WriteLine(
            $"Controller {userIndex} | " +
            $"Input: pitch={input.Pitch,5:F2} roll={input.Roll,5:F2} " +
            $"yaw={input.Yaw,5:F2} throttle={input.Throttle,5:F2} | " +
            $"Drone: X={state.Position.X,7:F2} Y={state.Position.Y,7:F2} " +
            $"Altitude={state.Position.Z,6:F2}m " +
            $"Speed={state.Velocity.Length(),6:F2}m/s " +
            $"Heading={state.YawDegrees,6:F1}°");
    }

    if (!found)
        Console.WriteLine("No XInput controller detected yet. Connect your controller...");

    await Task.Delay(50);
}
