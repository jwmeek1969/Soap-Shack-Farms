# Soap Shack Farms

### A realistic 3D farming simulator

Soap Shack Farms is an independently developed farming simulation game inspired by rural Kentucky farm life. Built using Godot and C#, the project aims to deliver an immersive farming experience featuring realistic environments, animal care, farm management and a working economy.

## Development Status

**Early Development — Pre-Alpha**

This project is being developed as part of a hands-on C# and game development learning journey.

## Technology

- Godot Engine (.NET)
- C#
- JetBrains Rider
- Git and GitHub
- Target platforms: macOS and Windows

## Implemented Features

- First-person player controller
- Walking, sprinting and jumping
- Mouse-controlled camera
- Player gravity and collision
- Procedurally generated rolling hills
- 200 × 200-meter farm environment
- Seed-based terrain generation
- Configurable terrain resolution
- Grass textures and materials
- Flattened building areas
- Smooth terrain transitions
- Terrain settings validation
- Performance benchmarking
- Environmental lighting and sky

## Terrain Performance

Initial development benchmarks on an Apple M5 MacBook Air:

| Resolution | Triangles | Generation Time | FPS |
|---|---:|---:|---:|
| 50 | 5,000 | 10 ms | 60 |
| 100 | 20,000 | 25 ms | 60 |
| 150 | 45,000 | 51 ms | 60 |
| 200 | 80,000 | 90 ms | 60 |
| 300 | 180,000 | 199 ms | 60 |
| 400 | 320,000 | 352 ms | 60 |

These are early terrain-only benchmarks and do not represent final game performance.

## Development Roadmap

- [x] Phase 1 — Game foundation and player controller
- [ ] Phase 2 — Farm environment and buildings
- [ ] Phase 3 — Animal systems
- [ ] Phase 4 — Animal care and management
- [ ] Phase 5 — Inventory and resources
- [ ] Phase 6 — Farming economy
- [ ] Phase 7 — Realistic simulation and physics
- [ ] Phase 8 — User interface
- [ ] Phase 9 — Save and load systems
- [ ] Phase 10 — Testing and game release

## Planned Features

- Traditional Kentucky tobacco barn
- Nigerian Dwarf goats
- Chickens, ducks and turkeys
- Animal breeding and genetics
- Feeding and watering systems
- Animal health management
- Crop cultivation and harvesting
- Farm equipment
- Dynamic weather
- Day and night cycles
- Realistic animal behavior
- Farm store and product sales
- Farm management and economic simulation

## Running the Project

1. Install Godot Engine with .NET support.
2. Install a compatible .NET SDK.
3. Clone this repository.
4. Import the `project.godot` file into Godot.
5. Build and run the project.

## Copyright

Copyright © 2026 Soap Shack Farms.

All rights reserved. Public availability of this repository does not grant permission to redistribute, modify or commercially use the project beyond applicable legal and platform permissions. Third-party assets remain subject to their respective licenses.