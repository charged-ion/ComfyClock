# ComfyClock

A client-side Valheim mod that shows the time as text on the HUD. See [ComfyClock/README.md](ComfyClock/README.md).

## Building

* Requirements
  * The .NET 8 SDK, Valheim, and BepInExPack Valheim (an r2modman profile works).
* Paths
  * `Directory.Build.props` sets `GamePath` and `BepInExPath` for the author's machine.
  * Change them there or pass `-p:GamePath=...` and `-p:BepInExPath=...` to the build.
* Publicized assemblies
  * The mod compiles against `valheim_Data/Managed/publicized_assemblies/*_publicized.dll` in the game folder.
  * Run `powershell -NoProfile -File publicize.ps1` to create them, and again after every game update.
* Commands
  * `dotnet test ComfyClock.Tests` runs the time-formatting tests, which need neither the game nor BepInEx.
  * `dotnet build ComfyClock -c Release` builds the mod and the Thunderstore zip into `ComfyClock/bin/Release`.
  * The build also copies `ComfyClock.dll` into `$(BepInExPath)/plugins`.

## Vendored files

`ComfyClock/ComfyLib` holds unedited copies from `redseiko/ComfyMods` (GPL-3.0):

| File                                 | Copied from                                         |
| :----------------------------------- | :-------------------------------------------------- |
| `Extensions/ConfigFileExtensions.cs` | `Pinnacle/ComfyLib/Extensions`, commit `9eafab8`    |
| `Extensions/UnityExtensions.cs`      | `Pinnacle/ComfyLib/Extensions`, commit `9eafab8`    |
| `UI/UIExtensions.cs`                 | `Pinnacle/ComfyLib/UI/Core`, commit `9eafab8`       |
| `UI/PanelDragger.cs`                 | `SearsCatalog/ComfyLib/UI/Components`, 2026-10-11   |

## License

GPL-3.0, see [LICENSE](LICENSE).
