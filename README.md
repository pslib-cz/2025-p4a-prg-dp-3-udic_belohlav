# DP3 - Endless World Simulation

Console app that simulates an endless hero journey with random locations and location-specific enemies. New locations/enemies can be added by creating new classes and registering them.

## Run

```bash
dotnet run --project src/Dp3WorldSimulation
```

## Tests

```bash
dotnet test
```

## Library Decision
World simulation logic is small and project-specific, so no external libraries are used for the core behavior. Unit tests use xUnit.
