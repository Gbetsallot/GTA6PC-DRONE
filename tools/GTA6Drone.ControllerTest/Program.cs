using System.Numerics;
using GTA6Drone.Core;

Console.WriteLine("GTA 6 Drone - Xbox Controller Flight Simulator");
Console.WriteLine("----------------------------------------------");
Console.WriteLine("Press A to take off | Press B to land");
Console.WriteLine("Left stick: forward/back and strafe | Right stick X: turn");
Console.WriteLine("LT: descend | RT: ascend | Ctrl+C: exit");
Console.WriteLine();
Console.WriteLine("Standalone physics test only; this does not connect to GTA 6.");

var drone = new DroneFlightController();
var wasTakeoffPressed = false;
var wasLandPressed = false;

while (true)
{
    var found = false;

    for (var userIndex = 0; userIndex < 4; userIndex++)
    {
        if (!WindowsXInputBackend.TryGetState(userIndex, out var gamepad))
            continue;

        found = true;

        var takeoffPressed = (gamepad.Buttons & GamepadButtons.South) != 0;
        var landPressed = (gamepad.Buttons & GamepadButtons.East) != 0;

        // React only when a button is first pressed, not on every polling cycle.
        if (takeoffPressed && !wasTakeoffPressed && !drone.State.IsFlying)
            drone.Launch(Vector3.Zero);

        if (landPressed && !wasLandPressed && drone.State.IsFlying)
            drone.Land();

        wasTakeoffPressed = takeoffPressed;
        wasLandPressed = landPressed;

        var input = GamepadInputMapper.Map(gamepad);
        var state = drone.Update(input, 0.05f);

        Console.WriteLine(
            $"Controller {userIndex} | {(state.IsFlying ? "FLYING" : "LANDED")} | " +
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
