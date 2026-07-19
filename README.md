# Meridian

[![ci](https://github.com/Pixnop/Meridian/actions/workflows/ci.yml/badge.svg)](https://github.com/Pixnop/Meridian/actions/workflows/ci.yml)

Per-dimension sky, weather and visual time for [Manifold](https://github.com/Pixnop/Manifold) custom
dimensions.

Meridian is a client-side Vintage Story mod that gives each dimension created with Manifold its
own sky, weather and time-of-day presentation, instead of sharing the overworld's. It is a
companion to Manifold, not part of its core.

## Relationship to Manifold

Meridian is a companion to Manifold, not part of its core. It consumes Manifold through the
published NuGet package `Pixnop.Manifold` at build time, and declares a runtime dependency
on the `manifold` mod. This keeps Meridian standalone and exercises Manifold's public API
surface the same way any third-party mod would.

| Layer            | Value    |
|------------------|----------|
| Repo             | Meridian |
| C# ns / assembly | Meridian |
| modid (runtime)  | meridian |
| Mod DB display   | Meridian |

## Status

This repository is pre-release scaffolding: it builds and loads as a client-side mod, but
implements no gameplay behavior yet. Full behavior is blocked until Manifold replicates
dimension metadata to the client and raises its local transit event; see
[Pixnop/Manifold#77](https://github.com/Pixnop/Manifold/issues/77).

## Build

Requires the .NET 10 SDK and a Vintage Story install. Set the `VINTAGE_STORY` environment
variable to the directory containing `VintagestoryAPI.dll`.

```
dotnet build Meridian.slnx -c Release
```

The Manifold reference is restored from NuGet automatically. `Manifold.dll` is excluded from
Meridian's build output (`ExcludeAssets=runtime`): at runtime the Manifold mod provides it.

## Test

```
dotnet test Meridian.slnx
```

Tests are pure unit tests against fakes/mocks of the Vintage Story API; they do not launch
the game. CI (GitHub Actions) builds and runs the tests with coverage on every push and
pull request.

## Package

```
dotnet build src/Meridian/Meridian.csproj -c Release -t:PackMod
```

Produces the Mod DB release zip at `release/Meridian-<version>.zip` (mod dll, `modinfo.json`
and `modicon.png` only; the game and Manifold dlls are provided at runtime).

## Layout

```
src/Meridian/                 the mod (MeridianModSystem)
tests/Meridian.Pure.Tests/    unit tests
```

## License

See [LICENSE](LICENSE).
