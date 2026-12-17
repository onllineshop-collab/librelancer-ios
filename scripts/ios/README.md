# Librelancer iOS port (iPad mini 2, iOS 12.2+, OpenGL ES 3.0)

This directory contains the macOS-side build scripts for the iOS port. Everything here is a
**local fork**; nothing is meant to be sent upstream (Librelancer does not accept AI-generated
contributions).

## What is in the port

| Area | Files |
| --- | --- |
| GLES 3.0 renderer path | `src/LibreLancer.Base/Graphics/Backends/OpenGL/*` (version parsing, screen FBO indirection, renderbuffer MSAA, BGRA readback/upload, ETC2 formats, extension gating) |
| UIKit/EAGL host | `src/LibreLancer.Base/Platforms/iOS/*` (`UIKitGame`, `GameView`, `UIKitHost`, `UIKitOverlay`, `IOSPlatform`) |
| App head | `src/lancer.ios/*` (`Program.cs`, `Info.plist`, `LaunchScreen.storyboard`) |
| ETC2 support | `src/LibreLancer.Base/Graphics/ETC2.cs`, `ImageLib/DDS.cs`, `tools/repack_textures.py` |
| Native helpers | `scripts/ios/build-ios-natives.sh` (lancerdecode, thorncompiler, blurgtext -> static `.a`) |

## Build on macOS / GitHub Actions

The build also runs in GitHub Actions (`.github/workflows/ios-build.yml`, macOS runner): it applies
`scripts/ios/patches/*.patch` to the three submodules, builds the native `.a` libraries, compiles
`LibreLancer.app` with the prebuilt shaders from `shaders-prebuilt/` (`-p:DisableShaders=True`) and
uploads an unsigned `.ipa` (`Payload/LibreLancer.app`) as the `LibreLancer-ios-arm64-ipa` artifact.
On a local Mac:

```bash
# prerequisites: Xcode + command line tools, .NET 10 SDK, `dotnet workload install ios`, CMake 3.21+
bash scripts/ios/build-ios-natives.sh          # once: builds arm64 static libs into src/lancer.ios/native/ios/lib
bash scripts/ios/build-ios.sh                  # builds src/lancer.ios/bin/Release/net10.0-ios/ios-arm64/LibreLancer.app
DEVICE_UDID=<udid> bash scripts/ios/build-ios.sh   # also installs and launches on a connected iPad
```

`build-ios.sh` passes `-p:EnableIOS=true` to `dotnet build` (and `-p:DisableShaders=True` when
`shaders-prebuilt/` is present). That global property makes `LibreLancer.Base`, `LibreLancer.Media`,
`LibreLancer.Thorn`, `LibreLancer` and `BlurgText` also target `net10.0-ios`; desktop builds are
unaffected when the property is not set. Set `USE_HOST_SHADERS=1` to recompile the shaders from HLSL
instead of using `shaders-prebuilt/` (needs DXC + SPIRV-Cross, which BuildLL builds for the host).

## Putting the game on the iPad

1. Run `tools/repack_textures.py --input <Freelancer> --output <Freelancer-iOS>` on a PC
   (transcodes DXT1/3/5 `.dds` to ETC2 so textures stay compressed in memory).
2. Copy the output folder to the iPad's `Files` app: *On My iPad > Librelancer > Documents*,
   as `Documents/Freelancer` (so `Documents/Freelancer/EXE/freelancer.ini` exists).
   Finder / iTunes file sharing works as well (`UIFileSharingEnabled` is set).
3. Start the app. On first launch it finds `Documents/Freelancer`, writes
   `Library/Application Support/Librelancer/librelancer.ini` and logs to `librelancer.log`
   in the same folder.

## Touch controls

* One finger = mouse cursor + left button (drag to move, tap to click, hold to fire/steer).
* Two-finger tap = right click. Two-finger drag = mouse wheel.
* The **Keys** button (top-right) toggles a strip of virtual keys
  (Esc, Tab, Ret, Spc, W/S/A/D/Q/E, F/R/T/G/M/L, F1, Shift).
* When the game enables text input (chat, callsigns, ...) the software keyboard appears.
