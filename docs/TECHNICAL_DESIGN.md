# Technical design

## Current boundary

The first milestone is a standalone C# flight model. It has no dependency on GTA assemblies, executable memory, injection, or undocumented game internals. This lets us develop and validate the handling model before a supported game integration exists.

## Core types

- `DroneInput`: normalized pitch, roll, yaw, and vertical throttle.
- `DroneSettings`: tunable speed, acceleration, drag, tilt, and altitude limits.
- `DroneState`: immutable position, velocity, attitude, and flight-status snapshot.
- `DroneFlightController`: deterministic launch, update, and land behavior.

Coordinates in the prototype are X=right, Y=forward, Z=up. Yaw is measured in degrees around the vertical axis.

## Future adapter

A future adapter may connect the core to documented, permitted single-player modding APIs for:
1. Input mapping and configurable key bindings.
2. Drone entity creation and cleanup.
3. Camera attachment and first-person view.
4. HUD, battery, signal, and return-to-owner features.

The adapter must be isolated from the core so game-version changes do not contaminate the flight model. Do not assume any API, file path, scripting hook, or mod loader exists until verified against the actual PC release and its published compatibility guidance.

## Safety and compatibility

- No anti-cheat bypass or online-play interference.
- No process-memory scanning or modification.
- Prefer documented modding interfaces.
- Test in offline/single-player environments only, where permitted.
- Fail closed if the game version or adapter capability is unknown.
