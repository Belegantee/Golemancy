---
paths:
  - "src/**"
  - "tests/**"
---

# Stardew Valley Modding Rules

This project builds a Stardew Valley 1.6 mod on SMAPI 4.x in C# (.NET 6).
These rules override any engine-specific guidance in the template.

## Look things up, don't guess
- Game and SMAPI APIs change between versions. Before using an API, check the
  Stardew Valley Wiki modding pages (https://stardewvalleywiki.com/Modding:Index)
  or the decompiled game code — never invent method signatures.
- Prefer SMAPI events and the content pipeline (`Helper.Events.Content.AssetRequested`,
  data assets like `Data/Objects`, `Data/BigCraftables`, `Data/Machines`) over
  Harmony patches. Use Harmony only when no event/data hook exists, and say why.

## Project layout
- `src/<ModName>/` — C# project (`<ModName>.csproj`, `ModEntry.cs`, `manifest.json`,
  `i18n/default.json`, `assets/`).
- Optional `src/[CP] <ModName>/` — Content Patcher pack for pure data/art edits.
- `manifest.json` needs `Name`, `Author`, `Version`, `UniqueID` (`Author.ModName`),
  `EntryDll`, `MinimumApiVersion`, and `UpdateKeys` once published.

## Code conventions
- `ModEntry : StardewModdingAPI.Mod`; wire events in `Entry(IModHelper helper)`.
- Use `Monitor.Log` for logging, never `Console.WriteLine`.
- Player-facing text goes through `Helper.Translation` (`i18n/`), never hardcoded.
- Tunable values live in a `ModConfig` class read via `Helper.ReadConfig<ModConfig>()`.
- Multiplayer: assume split-screen and co-op. Use `PerScreen<T>` for per-player
  state, check `Context.IsMainPlayer` before changing world state, and sync via
  `Helper.Multiplayer.SendMessage` when needed.
- Save data: use `Helper.Data.WriteSaveData` / `modData` dictionaries; never write
  custom types into the save file.

## Build and test
- `dotnet build` deploys to the game's `Mods/` folder via ModBuildConfig; set
  `GamePath` in the csproj or `stardewvalley.targets` if auto-detection fails.
- Verify by launching through SMAPI and reading the SMAPI console/log
  (`%AppData%/StardewValley/ErrorLogs/SMAPI-latest.txt`).
- Pure logic (formulas, data parsing) gets unit tests in `tests/`.
