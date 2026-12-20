namespace GTA6Drone.Core;

/// <summary>Keyboard controls understood by the game-independent input layer.</summary>
[Flags]
public enum DroneKeys
{
    None = 0,
    Forward = 1 << 0,
    Backward = 1 << 1,
    Right = 1 << 2,
    Left = 1 << 3,
    TurnRight = 1 << 4,
    TurnLeft = 1 << 5,
    Ascend = 1 << 6,
    Descend = 1 << 7
}

/// <summary>Converts a snapshot of pressed keys into normalized flight input.</summary>
public static class KeyboardInputMapper
{
    public static DroneInput Map(DroneKeys pressedKeys)
    {
        var pitch = Axis(pressedKeys, DroneKeys.Forward, DroneKeys.Backward);
        var roll = Axis(pressedKeys, DroneKeys.Right, DroneKeys.Left);
        var yaw = Axis(pressedKeys, DroneKeys.TurnRight, DroneKeys.TurnLeft);
        var throttle = Axis(pressedKeys, DroneKeys.Ascend, DroneKeys.Descend);

        return new DroneInput(pitch, roll, yaw, throttle);
    }

    private static float Axis(DroneKeys keys, DroneKeys positive, DroneKeys negative)
    {
        var positivePressed = (keys & positive) != 0;
        var negativePressed = (keys & negative) != 0;

        if (positivePressed == negativePressed)
            return 0f;

        return positivePressed ? 1f : -1f;
    }
}
