# SIPlugin

A [BepInEx 5](https://github.com/BepInEx/BepInEx) plugin for **Spirit Island** (Steam, Windows) that lets you replay games with a fixed random seed.

- **`seed.txt`:** put a whole number here and every new game uses it as its random seed. The same seed and setup give the same card draws and random results. Leave the file empty for normal random games.
- **`seedOut.txt`:** written when a match starts, with that match's seed.

No game files are modified; the plugin patches the game at runtime with Harmony.

## Install

1. Install [BepInEx 5 x64](https://github.com/BepInEx/BepInEx/releases) into the Spirit Island folder (the one with `SpiritIsland.exe`), then start the game once.
2. Put `SIPlugin.dll` in `BepInEx/plugins/SIPlugin/`.
3. Start the game. `seed.txt` is created in that folder.

## Use

- **Fix the seed:** write a number such as `12345` in `seed.txt`. It applies to the next game you create.
- **Replay a match:** copy the number from `seedOut.txt` into `seed.txt`.
- **Multiplayer:** every player needs the plugin and the same `seed.txt`.

## Build

```
dotnet build -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Spirit Island"
```

The build references your own game install. Output: `bin/Release/SIPlugin.dll`.
