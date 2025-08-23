#!/bin/bash

# Ensure the releases directory exists
dir="RELEASES"
if [ ! -d "${dir}" ]; then
    mkdir ${dir}
fi

# Get version from user
read -p "VERSION: " ver
if [ -z "$ver" ]; then
    echo "Version cannot be empty."
    exit 1
fi

# Define project and output paths
PROJECT_NAME="Jellyfin.Plugin.Paperboy"
PROJECT_DIR="${PROJECT_NAME}"
PUBLISH_DIR="${PROJECT_DIR}/bin/Release/net8.0/publish/"
ZIP_FILE="${dir}/${PROJECT_NAME}-v${ver}.zip"

# Run dotnet publish
echo "--- Publishing project ---"
dotnet publish "${PROJECT_DIR}/${PROJECT_NAME}.csproj" -c Release -o "${PUBLISH_DIR}"

# Check if publish was successful
if [ $? -ne 0 ]; then
    echo "dotnet publish failed. Aborting."
    exit 1
fi

# Create the zip file from the publish directory
echo "--- Creating zip file ---"
(cd "${PUBLISH_DIR}" && zip -r "../../../../${ZIP_FILE}" .)

# Check if zip was successful
if [ $? -ne 0 ]; then
    echo "zip command failed. Aborting."
    exit 1
fi

echo "---"
echo "Successfully created package: ${ZIP_FILE}"
echo "CHECKSUM: `md5sum ${ZIP_FILE}`"