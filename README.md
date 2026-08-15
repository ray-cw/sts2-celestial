# Celestial

A [Slay the Spire 2](https://store.steampowered.com/app/2868840/Slay_the_Spire_2/) character mod built from [Alchyr.Sts2.Templates](https://github.com/Alchyr/ModTemplate-StS2).

Requires **STS2 v0.107+**, **BaseLib**, **.NET SDK 9+**, and **MegaDot 4.5.1** (or matching Godot .NET 4.5.1). Do not export packs with Godot 4.6+.

## Setup

1. Copy `Directory.Build.props.example` to `Directory.Build.props`.
2. Set `<GodotPath>` to your MegaDot/Godot 4.5.1 binary. Uncomment `<Sts2Path>` if the game is not auto-detected.
3. Subscribe to [BaseLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3737335127) on the Steam Workshop.
4. Restore and build:

```bash
dotnet build Celestial.sln
```

Publishing (not just building) is required whenever localization, images, or scenes change, so Godot can write `Celestial.pck` into the game mods folder.

## License

Mod source in this repository. Slay the Spire 2 and MegaDot are Mega Crit properties.
