#!/usr/bin/env bash
# Builds the native static libraries the iOS port links into the app (arm64, iOS 12.2+):
#   liblancerdecode.a  - audio decoders (MP3/FLAC/OGG/Opus/WAV)     extern/lancerdecode
#   libthorncompiler.a - Lua 3.2 compiler for .thn cutscene scripts extern/thorncompiler
#   libblurgtext.a     - text shaping (FreeType + HarfBuzz + Raqm + SheenBidi + libunibreak + plutosvg)
# Run on macOS with Xcode command line tools (and CMake 3.21+) installed.
#
# Output: src/lancer.ios/native/ios/lib/*.a  (picked up by src/lancer.ios/lancer.ios.csproj)
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
OUT="$ROOT/src/lancer.ios/native/ios"
BUILD="$OUT/build"
LIB="$OUT/lib"
TOOLCHAIN="$ROOT/scripts/ios/ios.toolchain.cmake"
IOS_MIN="${IOS_MIN:-12.2}"
JOBS="$(sysctl -n hw.ncpu 2>/dev/null || echo 4)"

if [[ "$(uname -s)" != "Darwin" ]]; then
  echo "error: build-ios-natives.sh must be run on macOS (needs Xcode's iOS SDK)" >&2
  exit 1
fi

mkdir -p "$BUILD" "$LIB"

COMMON=(
  -G "Unix Makefiles"
  -DCMAKE_TOOLCHAIN_FILE="$TOOLCHAIN"
  -DCMAKE_BUILD_TYPE=Release
  -DCMAKE_OSX_DEPLOYMENT_TARGET="$IOS_MIN"
  -DCMAKE_XCODE_ATTRIBUTE_ONLY_ACTIVE_ARCH=NO
)

echo "==> lancerdecode"
cmake -S "$ROOT/extern/lancerdecode" -B "$BUILD/lancerdecode" "${COMMON[@]}" \
  -DLANCERDECODE_LIB_TYPE=STATIC
cmake --build "$BUILD/lancerdecode" -j "$JOBS"
cp "$BUILD/lancerdecode/liblancerdecode.a" "$LIB/liblancerdecode.a"

echo "==> thorncompiler"
cmake -S "$ROOT/extern/thorncompiler" -B "$BUILD/thorncompiler" "${COMMON[@]}" \
  -DTHORNCOMPILER_LIB_TYPE=STATIC
cmake --build "$BUILD/thorncompiler" -j "$JOBS"
cp "$BUILD/thorncompiler/libthorncompiler.a" "$LIB/libthorncompiler.a"

echo "==> blurgtext (downloads and builds FreeType + HarfBuzz on first run)"
cmake -S "$ROOT/extern/blurgtext" -B "$BUILD/blurgtext" "${COMMON[@]}" \
  -DBT_LIB_TYPE=STATIC \
  -DBT_BUILD_DEMO=OFF \
  -DBT_ENABLE_SYSTEMFONTS=ON \
  -DBT_BUILD_FTHB=ON \
  -DFT_DOWNLOADS_DIR="$BUILD/ft-hb-downloads"
cmake --build "$BUILD/blurgtext" -j "$JOBS"

# blurgtext is built from several static archives (its own code plus the bundled deps).
# Merge everything into a single libblurgtext.a so the .NET project only needs one NativeReference.
ARCHIVES=("$BUILD/blurgtext/libblurgtext.a")
for name in libraqm.a libsheenbidi.a libunibreak.a libplutosvg.a libplutovg.a; do
  f="$(find "$BUILD/blurgtext" -name "$name" -not -path '*/CMakeFiles/*' | head -n 1)"
  if [[ -z "$f" ]]; then
    echo "error: could not find $name in $BUILD/blurgtext" >&2
    exit 1
  fi
  ARCHIVES+=("$f")
done
FT_LIB="$(find "$BUILD/blurgtext" -path '*FT2*' -name 'libfreetype.a' | head -n 1)"
HB_LIB="$(find "$BUILD/blurgtext" -name 'libharfbuzz.a' | head -n 1)"
if [[ -z "$FT_LIB" || -z "$HB_LIB" ]]; then
  echo "error: freetype/harfbuzz archives not found (FT='$FT_LIB' HB='$HB_LIB')" >&2
  exit 1
fi
ARCHIVES+=("$FT_LIB" "$HB_LIB")

rm -f "$LIB/libblurgtext.a"
xcrun libtool -static -o "$LIB/libblurgtext.a" "${ARCHIVES[@]}"

echo
echo "Built:"
ls -lh "$LIB"
echo "Verify architectures with: xcrun lipo -info $LIB/*.a"
