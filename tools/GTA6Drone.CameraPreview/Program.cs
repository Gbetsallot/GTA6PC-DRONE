using System.Numerics;
using GTA6Drone.Core;
using SDL3;

const int width = 960;
const int height = 600;

if (!SDL.Init(SDL.InitFlags.Video))
{
    Console.Error.WriteLine($"SDL video initialization failed: {SDL.GetError()}");
    return;
}

if (!SDL.CreateWindowAndRenderer("GTA6 Drone - First-Person Preview", width, height, 0, out var window, out var renderer))
{
    Console.Error.WriteLine($"Could not create preview window: {SDL.GetError()}");
    SDL.Quit();
    return;
}

var drone = new DroneFlightController();
var running = true;
var wasTakeoffPressed = false;
var wasLandPressed = false;

Console.WriteLine("First-person preview started. This is a generated test scene, not GTA VI footage.");
Console.WriteLine("Connect a controller: A/Cross = take off, B/Circle = land. Close the preview window to exit.");

try
{
    while (running)
    {
        while (SDL.PollEvent(out var e))
        {
            if ((SDL.EventType)e.Type == SDL.EventType.Quit)
                running = false;
        }

        var hasController = SdlGamepadBackend.TryGetState(out var gamepad, out var controllerName);
        if (!hasController)
            gamepad = default;

        var takeoffPressed = (gamepad.Buttons & GamepadButtons.South) != 0;
        var landPressed = (gamepad.Buttons & GamepadButtons.East) != 0;

        if (takeoffPressed && !wasTakeoffPressed && !drone.State.IsFlying)
            drone.Launch(Vector3.Zero);
        if (landPressed && !wasLandPressed && drone.State.IsFlying)
            drone.Land();

        wasTakeoffPressed = takeoffPressed;
        wasLandPressed = landPressed;

        var state = drone.Update(GamepadInputMapper.Map(gamepad), 1f / 60f);
        var camera = DroneFirstPersonCamera.CreateView(state);

        DrawPreview(renderer, camera, state, hasController, controllerName);
        SDL.RenderPresent(renderer);
        SDL.Delay(16);
    }
}
finally
{
    SDL.DestroyRenderer(renderer);
    SDL.DestroyWindow(window);
    SDL.Quit();
}

static void DrawPreview(IntPtr renderer, DroneCameraView camera, DroneState state, bool hasController, string controllerName)
{
    const float centerX = width / 2f;
    const float centerY = height / 2f;

    SetColor(renderer, 72, 145, 205);
    SDL.RenderClear(renderer);

    var pitchOffset = Math.Clamp(camera.PitchDegrees, -45f, 45f) * 3.2f;
    var horizonY = centerY + pitchOffset;
    var rollRadians = camera.RollDegrees * MathF.PI / 180f;

    SetColor(renderer, 42, 75, 66);
    DrawRotatedLine(renderer, centerX, horizonY, 0, height, rollRadians);
    DrawRotatedLine(renderer, centerX, horizonY, width, height, rollRadians);

    SetColor(renderer, 190, 205, 185);
    DrawRotatedLine(renderer, centerX - 300, horizonY, centerX + 300, horizonY, rollRadians);

    // Perspective ground grid: a simple synthetic environment to test camera orientation.
    SetColor(renderer, 95, 135, 112);
    for (var i = -6; i <= 6; i++)
    {
        var bottomX = centerX + i * 95f;
        DrawRotatedLine(renderer, centerX, horizonY + 3, bottomX, height, rollRadians);
    }

    for (var i = 1; i <= 9; i++)
    {
        var t = i / 10f;
        var y = horizonY + (height - horizonY) * t * t;
        DrawRotatedLine(renderer, 0, y, width, y, rollRadians);
    }

    // Fixed reticle and minimal first-person HUD.
    SetColor(renderer, 245, 245, 235);
    SDL.RenderLine(renderer, centerX - 18, centerY, centerX - 5, centerY);
    SDL.RenderLine(renderer, centerX + 5, centerY, centerX + 18, centerY);
    SDL.RenderLine(renderer, centerX, centerY - 18, centerX, centerY - 5);
    SDL.RenderLine(renderer, centerX, centerY + 5, centerX, centerY + 18);

    SetColor(renderer, 12, 22, 30);
    SDL.RenderDebugText(renderer, 18, 18, "SYNTHETIC FIRST-PERSON CAMERA PREVIEW - NOT GTA VI FOOTAGE");
    SDL.RenderDebugText(renderer, 18, 42, $"CAMERA: {(camera.IsActive ? "ACTIVE" : "INACTIVE")}   CONTROLLER: {(hasController ? controllerName : "NOT CONNECTED")}");
    SDL.RenderDebugText(renderer, 18, 66, $"ALT: {state.Position.Z:F1}m   HEADING: {camera.YawDegrees:F1}   PITCH: {camera.PitchDegrees:F1}   ROLL: {camera.RollDegrees:F1}");
    SDL.RenderDebugText(renderer, 18, 90, $"BATTERY: {state.BatteryPercent:F0}%   SIGNAL: {state.SignalStrengthPercent:F0}%   FOV: {camera.FieldOfViewDegrees:F0}");
    SDL.RenderDebugText(renderer, 18, height - 28, "A / CROSS: TAKE OFF     B / CIRCLE: LAND     CLOSE WINDOW: EXIT");
}

static void DrawRotatedLine(IntPtr renderer, float x1, float y1, float x2, float y2, float radians)
{
    const float cx = width / 2f;
    const float cy = height / 2f;
    var cos = MathF.Cos(radians);
    var sin = MathF.Sin(radians);

    var ax = x1 - cx;
    var ay = y1 - cy;
    var bx = x2 - cx;
    var by = y2 - cy;

    SDL.RenderLine(renderer,
        cx + ax * cos - ay * sin,
        cy + ax * sin + ay * cos,
        cx + bx * cos - by * sin,
        cy + bx * sin + by * cos);
}

static void SetColor(IntPtr renderer, byte r, byte g, byte b) =>
    SDL.SetRenderDrawColor(renderer, r, g, b, 255);
