# OtMegingjordSlotFix

BepInEx plugin for Valheim. Makes OtMegingjord's upgrade bonus work when more than one utility item is worn (ExtraSlots' extra utility slots), whatever order the items were equipped in. See `package/README.md` for what it does and why.

## Build
Needs Valheim and a BepInEx install (a Gale/r2modman profile works) for reference assemblies, and a C# compiler (Visual Studio Build Tools Roslyn `csc.exe`).

```powershell
./build.ps1                 # builds dist/OtMegingjordSlotFix.dll
./build.ps1 -Package        # also builds dist/Scooby_Drew902-OtMegingjordSlotFix-<version>.zip (Thunderstore layout)
./build.ps1 -ValheimDir 'D:\Steam\steamapps\common\Valheim' -BepInExDir '<profile>\BepInEx'
```

## Layout
- `src/OtMegingjordSlotFix.cs` - the whole plugin
- `package/` - manifest.json, README.md, CHANGELOG.md, icon.png for publishing
- `build.ps1` - build + package script

Plugin ID: `scooby_drew902.valheim.otmegingjordslotfix`.

## License
GPL-3.0. See `LICENSE`.
