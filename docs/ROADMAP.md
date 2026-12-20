# Roadmap

## Milestone 0 — foundation
- [x] Create repository and document scope.
- [x] Add standalone flight-control core.
- [ ] Build and run the core locally with the .NET 8 SDK.

## Milestone 1 — handling prototype
- [ ] Add automated tests for launch, landing, input clamping, speed, and altitude limits.
- [ ] Tune acceleration, drag, and yaw response.
- [x] Add battery and signal simulation.

## Milestone 2 — controls and presentation
- [ ] Define configurable keyboard/controller bindings.
- [x] Prototype a game-independent first-person camera pose (camera attached to drone; no third-person mode).
- [x] Add automatic return-to-owner behavior when signal becomes weak.
- [x] Build a standalone synthetic first-person preview window with a basic HUD (test scene only; not GTA VI footage).\n- [ ] Connect a live first-person camera feed through a verified game adapter.

## Milestone 3 — game integration research
- [ ] Confirm GTA VI PC availability and official/established modding options.
- [ ] Select a documented, permitted single-player integration path.
- [ ] Implement a separate adapter only after APIs and compatibility are verified.

## Milestone 4 — in-game validation
- [ ] Validate spawning, control response, camera, cleanup, and save/load behavior.
- [ ] Publish installation and compatibility instructions only after real testing.

Milestones are intentionally gated: the repository does not claim that a working GTA VI mod or PC integration exists yet.
