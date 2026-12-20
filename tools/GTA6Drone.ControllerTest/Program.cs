using System.Numerics;
using GTA6Drone.Core;

Console.WriteLine("GTA 6 Drone - Controller Flight Simulator");
Console.WriteLine("-----------------------------------------");
Console.WriteLine("Xbox: A take off / B land");
Console.WriteLine("PlayStation: Cross (X) take off / Circle (O) land");
Console.WriteLine("Left stick: forward/back and strafe | Right stick X: turn");
Console.WriteLine("LT/L2: descend | RT/R2: ascend | Ctrl+C: exit");
Console.WriteLine();
Console.WriteLine("Standalone physics test only; this does not connect to GTA 6.");
Console.WriteLine("Camera: first-person only; pose telemetry is shown while flying.");
Console.WriteLine();

var drone = new DroneFlightController();
var wasTakeoffPressed = false;
var wasLandPressed = false;

while (true)
{
    if (!SdlGamepadBackend.TryGetState(out var gamepad, out var controllerName))
    {
        Console.WriteLine("No supported controller detected. Connect an Xbox or PlayStation controller...");
        await Task.Delay(500);
        continue;
    }

    var takeoffPressed = (gamepad.Buttons & GamepadButtons.South) != 0;
    var landPressed = (gamepad.Buttons & GamepadButtons.East) != 0;

    if (takeoffPressed && !wasTakeoffPressed && !drone.State.IsFlying)
        drone.Launch(Vector3.Zero);

    if (landPressed && !wasLandPressed && drone.State.IsFlying)
        drone.Land();

    wasTakeoffPressed = takeoffPressed;
    wasLandPressed = landPressed;

    var input = GamepadInputMapper.Map(gamepad);
    var state = drone.Update(input, 0.05f);
    var camera = DroneFirstPersonCamera.CreateView(state);

    Console.WriteLine(
        $"{controllerName} | {(state.IsReturning ? "RETURNING TO OWNER" : state.IsFlying ? "FLYING" : "LANDED")} | " +
        $"Battery: {state.BatteryPercent,5:F1}% | Signal: {state.SignalStrengthPercent,5:F1}% | " +
        $"Input: pitch={input.Pitch,5:F2} roll={input.Roll,5:F2} " +
        $"yaw={input.Yaw,5:F2} throttle={input.Throttle,5:F2} | " +
        $"Drone: X={state.Position.X,7:F2} Y={state.Position.Y,7:F2} " +
        $"Altitude={state.Position.Z,6:F2}m " +
        $"Speed={state.Velocity.Length(),6:F2}m/s " +
        $"Heading={state.YawDegrees,6:F1}° | " +
        $"FP Camera: {(camera.IsActive ? "ACTIVE" : "INACTIVE")} " +
        $"Position=({camera.Position.X:F1}, {camera.Position.Y:F1}, {camera.Position.Z:F1}) " +
        $"Yaw={camera.YawDegrees:F1}° Pitch={camera.PitchDegrees:F1}° " +
        $"Roll={camera.RollDegrees:F1}° FOV={camera.FieldOfViewDegrees:F0}°");

    await Task.Delay(50);
}
