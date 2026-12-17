# CMake toolchain for building Librelancer's native helper libraries for iOS (arm64 device).
# Used by scripts/ios/build-ios-natives.sh. Requires macOS + Xcode command line tools.

set(CMAKE_SYSTEM_NAME iOS)
set(CMAKE_OSX_ARCHITECTURES "arm64" CACHE STRING "" FORCE)
set(CMAKE_OSX_DEPLOYMENT_TARGET "12.2" CACHE STRING "" FORCE)
set(CMAKE_OSX_SYSROOT "iphoneos" CACHE STRING "" FORCE)

# Don't try to run iOS binaries while configuring
set(CMAKE_TRY_COMPILE_TARGET_TYPE STATIC_LIBRARY)

# CMake's Darwin.cmake forces find_*() to search only the iOS SDK sysroot when cross-compiling,
# which hides our own install prefixes (CMAKE_PREFIX_PATH) from nested find_package(Freetype) calls
# in HarfBuzz. Search both the SDK and the prefixes instead; host tools are never re-rooted.
set(CMAKE_FIND_ROOT_PATH_MODE_PROGRAM NEVER)
set(CMAKE_FIND_ROOT_PATH_MODE_LIBRARY BOTH)
set(CMAKE_FIND_ROOT_PATH_MODE_INCLUDE BOTH)
set(CMAKE_FIND_ROOT_PATH_MODE_PACKAGE BOTH)
