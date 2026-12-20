# GTA6PC-DRONE

An experimental PC drone gameplay-mod project for Grand Theft Auto VI.

> **Compatibility status:** this repository currently contains a game-independent flight-control prototype and design scaffolding. It is not yet an installable GTA VI mod. The game integration layer must wait for a supported PC release, confirmed modding interfaces, and safe compatibility testing.

## Project goals

- A controllable, remote-operated quadcopter.
- Responsive, configurable flight controls.
- First-person camera support and a clean HUD.
- Optional camera recording / photo mode.
- Sensible safeguards: return-to-owner, signal-loss behavior, and collision-aware limits where the game API permits.

## Repository layout

- `src/GTA6Drone.Core/` — game-independent flight state and simulation logic.
- `docs/TECHNICAL_DESIGN.md` — integration boundaries and design notes.
- `docs/ROADMAP.md` — staged development plan.

## Development

The core is designed to stay independent of GTA-specific assemblies. A future game adapter will translate supported game input, entity, camera, and lifecycle APIs into the core interfaces.

No game memory editing, anti-cheat bypass, or online-play interference is part of this project. Initial integration should be limited to offline / single-player testing and documented, permitted modding interfaces.

## Current milestone

**Milestone 0 — project foundation:** define the flight model and integration boundary without pretending undocumented game APIs are available.

See [the roadmap](docs/ROADMAP.md) and [technical design](docs/TECHNICAL_DESIGN.md).
