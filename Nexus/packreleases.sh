#!/bin/bash

# Builds the plugin and packages it into the release folder:
#   release/*.dll              - raw DLLs, same set build_n_copy.sh copies into BepInEx/plugins
#   release/Plugins.zip        - those same DLLs, zipped flat
#   release/FSCheatVortex.zip  - those same DLLs, zipped nested under BepInEx/plugins/ (for Vortex)

set -e

# Color codes
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
PURPLE='\033[0;35m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

print_colored() {
    echo -e "${1}${2}${NC}"
}

print_separator() {
    echo -e "${CYAN}================================================${NC}"
}

# The script is in Nexus/, the project one folder above
SRC_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$SRC_DIR"

# Auto-detect project name from .csproj file
PROJECT_NAME=""
for file in *.csproj; do
    if [ -f "$file" ]; then
        PROJECT_NAME=$(basename "$file" .csproj)
        break
    fi
done

if [ -z "$PROJECT_NAME" ]; then
    PROJECT_NAME=$(basename "$SRC_DIR")
    print_colored $YELLOW "⚠️  No .csproj file found, using directory name: $PROJECT_NAME"
else
    print_colored $BLUE "🔍 Detected project: $PROJECT_NAME"
fi

print_separator
print_colored $YELLOW "🔨 Starting build process..."
print_separator

print_colored $CYAN "⚙️  Building $PROJECT_NAME..."
dotnet build --configuration Release

print_colored $GREEN "✅ Build completed successfully!"

print_separator
print_colored $YELLOW "📦 Staging DLLs for packaging..."

RELEASE_DIR="$SRC_DIR/release"
STAGE_DIR="$RELEASE_DIR/stage"
rm -rf "$STAGE_DIR"
mkdir -p "$STAGE_DIR"

# Find the built main DLL
DLL_PATH=$(find . -name "${PROJECT_NAME}.dll" -path "*/bin/Release/*" | head -1)

if [ -z "$DLL_PATH" ]; then
    print_colored $RED "❌ Error: Could not find ${PROJECT_NAME}.dll in build output!"
    exit 1
fi

print_colored $BLUE "📄 Found main DLL: $DLL_PATH"
cp "$DLL_PATH" "$STAGE_DIR/"
print_colored $GREEN "✅ Staged $(basename "$DLL_PATH")"

# Check if out.txt exists and stage additional DLLs, same search order as build_n_copy.sh
if [ -f "out.txt" ]; then
    print_colored $YELLOW "📋 Found out.txt, staging additional DLLs..."

    while IFS= read -r dll_name || [ -n "$dll_name" ]; do
        dll_name=$(echo "$dll_name" | tr -d '\n\r' | xargs)
        [ -z "$dll_name" ] && continue

        ADDITIONAL_DLL_PATH=""

        # 1. Build output
        ADDITIONAL_DLL_PATH=$(find . -name "$dll_name" -path "*/bin/Release/*" | head -1)

        # 2. Dependencies folder
        if [ -z "$ADDITIONAL_DLL_PATH" ] && [ -d "Dependencies" ]; then
            ADDITIONAL_DLL_PATH=$(find Dependencies -name "$dll_name" -type f | head -1)
        fi

        # 3. deps folder
        if [ -z "$ADDITIONAL_DLL_PATH" ] && [ -d "deps" ]; then
            ADDITIONAL_DLL_PATH=$(find deps -name "$dll_name" -type f | head -1)
        fi

        # 4. Current directory
        if [ -z "$ADDITIONAL_DLL_PATH" ] && [ -f "$dll_name" ]; then
            ADDITIONAL_DLL_PATH="$dll_name"
        fi

        if [ -n "$ADDITIONAL_DLL_PATH" ]; then
            cp "$ADDITIONAL_DLL_PATH" "$STAGE_DIR/"
            print_colored $GREEN "✅ Staged $dll_name (from $ADDITIONAL_DLL_PATH)"
        else
            print_colored $RED "❌ Not found in any search location: $dll_name"
            exit 1
        fi
    done < out.txt
else
    print_colored $BLUE "ℹ️  No out.txt found, skipping additional DLLs"
fi

print_separator
print_colored $YELLOW "📄 Copying raw DLLs into release/..."

rm -f "$RELEASE_DIR"/*.dll
cp "$STAGE_DIR"/*.dll "$RELEASE_DIR/"
print_colored $GREEN "✅ Copied raw DLLs to release/"

print_separator
print_colored $YELLOW "🗜️  Packing archives..."

rm -f "$RELEASE_DIR/Plugins.zip" "$RELEASE_DIR/${PROJECT_NAME}Vortex.zip"

# Plugins.zip: flat files, ready to drop into BepInEx/plugins
(cd "$STAGE_DIR" && zip -r "$RELEASE_DIR/Plugins.zip" .)
print_colored $GREEN "✅ Created release/Plugins.zip"

# Vortex zip: same files nested under BepInEx/plugins/
VORTEX_ROOT="$RELEASE_DIR/vortex_stage"
rm -rf "$VORTEX_ROOT"
mkdir -p "$VORTEX_ROOT/BepInEx/plugins"
cp "$STAGE_DIR"/* "$VORTEX_ROOT/BepInEx/plugins/"
(cd "$VORTEX_ROOT" && zip -r "$RELEASE_DIR/${PROJECT_NAME}Vortex.zip" BepInEx)
print_colored $GREEN "✅ Created release/${PROJECT_NAME}Vortex.zip"

# Cleanup staging directories
rm -rf "$STAGE_DIR" "$VORTEX_ROOT"

print_separator
print_colored $GREEN "🎉 Packaging completed successfully!"
print_colored $PURPLE "📄 release/*.dll"
print_colored $PURPLE "📦 release/Plugins.zip"
print_colored $PURPLE "📦 release/${PROJECT_NAME}Vortex.zip"
print_separator
