#!/bin/bash
set -e

# Setup .NET environment
export DOTNET_ROOT=/app/.dotnet
export PATH=$PATH:/app/.dotnet:/app/.dotnet/tools

# Restore tools
dotnet tool restore

# Build the project
dotnet build Jellyfin.Plugin.Paperboy/Jellyfin.Plugin.Paperboy.csproj

# Run tests
dotnet test tests/Jellyfin.Plugin.Paperboy.Tests/Jellyfin.Plugin.Paperboy.Tests.csproj
