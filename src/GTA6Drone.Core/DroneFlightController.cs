using System.Numerics;

namespace GTA6Drone.Core;

/// <summary>
/// A deterministic, game-independent quadcopter flight prototype.
/// Call Update with a frame delta and normalized pilot input.
/// This class deliberately has no GTA-specific or process-memory dependencies.
/// </summary>
public sealed class DroneFlightController
{
    private readonly DroneSettings _settings;
    private Vector3 _position;
    private Vector3 _velocity;
    private Vector3 _ownerPosition;
    private float _yawDegrees;
    private float _pitchDegrees;
    private float _rollDegrees;
    private float _batteryPercent = 100f;
    private float _signalStrengthPercent = 100f;
    private bool _isFlying;
    private bool _isReturning;

    public DroneFlightController(DroneSettings? settings = null)
    {
        _settings = settings ?? new DroneSettings();
        _settings.Validate();
    }

    public DroneState State => new(
        _position, _velocity, _yawDegrees, _pitchDegrees, _rollDegrees,
        _isFlying, _batteryPercent, _signalStrengthPercent, _isReturning);

    public void Launch(Vector3 startingPosition)
    {
        _position = new Vector3(startingPosition.X, startingPosition.Y,
            Math.Clamp(startingPosition.Z, _settings.MinAltitude, _settings.MaxAltitude));
        _ownerPosition = _position;
        _velocity = Vector3.Zero;
        _yawDegrees = 0f;
        _pitchDegrees = 0f;
        _rollDegrees = 0f;
        _batteryPercent = 100f;
        _signalStrengthPercent = 100f;
        _isReturning = false;
        _isFlying = true;
    }

    public void Land()
    {
        _velocity = Vector3.Zero;
        _position.Z = _settings.MinAltitude;
        _pitchDegrees = 0;
        _rollDegrees = 0;
        _isReturning = false;
        _isFlying = false;
    }

    public DroneState Update(DroneInput rawInput, float deltaSeconds)
    {
        if (!float.IsFinite(deltaSeconds) || deltaSeconds <= 0f || deltaSeconds > 0.25f)
            throw new ArgumentOutOfRangeException(nameof(deltaSeconds),
                "Use a finite frame delta between 0 and 0.25 seconds.");

        if (!_isFlying)
            return State;

        _batteryPercent = MathF.Max(0f,
            _batteryPercent - (100f / _settings.BatteryLifeSeconds) * deltaSeconds);

        var distanceBeforeMovement = Vector3.Distance(_position, _ownerPosition);
        _signalStrengthPercent = CalculateSignal(distanceBeforeMovement);
        _isReturning = _signalStrengthPercent <= _settings.AutoReturnSignalPercent;

        var input = _isReturning ? CreateReturnInput() : rawInput.Clamped();
        _yawDegrees = WrapDegrees(_yawDegrees + input.Yaw * _settings.YawDegreesPerSecond * deltaSeconds);

        var maxTilt = _settings.MaxTiltDegrees;
        _pitchDegrees = -input.Pitch * maxTilt;
        _rollDegrees = input.Roll * maxTilt;

        var yawRadians = DegreesToRadians(_yawDegrees);
        var forward = new Vector3(MathF.Sin(yawRadians), MathF.Cos(yawRadians), 0f);
        var right = new Vector3(MathF.Cos(yawRadians), -MathF.Sin(yawRadians), 0f);

        var horizontalAcceleration =
            (forward * input.Pitch + right * input.Roll) * _settings.Acceleration;

        _velocity.X += horizontalAcceleration.X * deltaSeconds;
        _velocity.Y += horizontalAcceleration.Y * deltaSeconds;

        var horizontalVelocity = new Vector2(_velocity.X, _velocity.Y);
        var speed = horizontalVelocity.Length();
        if (speed > _settings.MaxSpeed)
        {
            horizontalVelocity *= _settings.MaxSpeed / speed;
            _velocity.X = horizontalVelocity.X;
            _velocity.Y = horizontalVelocity.Y;
        }

        var dragFactor = MathF.Max(0f, 1f - _settings.Drag * deltaSeconds);
        _velocity.X *= dragFactor;
        _velocity.Y *= dragFactor;
        _velocity.Z += input.Throttle * _settings.VerticalAcceleration * deltaSeconds;

        _position += _velocity * deltaSeconds;
        if (_position.Z <= _settings.MinAltitude)
        {
            _position.Z = _settings.MinAltitude;
            _velocity.Z = MathF.Max(0f, _velocity.Z);
        }
        else if (_position.Z >= _settings.MaxAltitude)
        {
            _position.Z = _settings.MaxAltitude;
            _velocity.Z = MathF.Min(0f, _velocity.Z);
        }

        _signalStrengthPercent = CalculateSignal(Vector3.Distance(_position, _ownerPosition));
        return State;
    }

    private DroneInput CreateReturnInput()
    {
        var toOwner = _ownerPosition - _position;
        var horizontal = new Vector2(toOwner.X, toOwner.Y);
        if (horizontal.LengthSquared() < 0.0001f)
            return new DroneInput(0f, 0f, 0f, 0f);

        var direction = Vector2.Normalize(horizontal);
        var yawRadians = DegreesToRadians(_yawDegrees);
        var forward = new Vector2(MathF.Sin(yawRadians), MathF.Cos(yawRadians));
        var right = new Vector2(MathF.Cos(yawRadians), -MathF.Sin(yawRadians));

        return new DroneInput(
            Vector2.Dot(direction, forward),
            Vector2.Dot(direction, right),
            0f,
            0f).Clamped();
    }

    private float CalculateSignal(float distance) =>
        Math.Clamp(100f * (1f - distance / _settings.SignalRangeMeters), 0f, 100f);

    private static float DegreesToRadians(float degrees) => degrees * (MathF.PI / 180f);
    private static float WrapDegrees(float degrees) => (degrees % 360f + 360f) % 360f;
}
