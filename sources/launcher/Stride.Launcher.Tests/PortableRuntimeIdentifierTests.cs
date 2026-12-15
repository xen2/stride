// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Runtime.InteropServices;
using Stride.Core.Assets;
using Xunit;

namespace Stride.Launcher.Tests;

public class PortableRuntimeIdentifierTests
{
    [Theory]
    // Microsoft's .NET: the runtime identifier is already portable
    [InlineData("win-x64", "Windows", Architecture.X64, "win-x64")]
    [InlineData("win-arm64", "Windows", Architecture.Arm64, "win-arm64")]
    [InlineData("osx-arm64", "OSX", Architecture.Arm64, "osx-arm64")]
    [InlineData("linux-x64", "Linux", Architecture.X64, "linux-x64")]
    [InlineData("linux-arm64", "Linux", Architecture.Arm64, "linux-arm64")]
    [InlineData("linux-musl-x64", "Linux", Architecture.X64, "linux-musl-x64")]
    // .NET built by a Linux distribution
    [InlineData("ubuntu.24.04-x64", "Linux", Architecture.X64, "linux-x64")]
    [InlineData("fedora.43-arm64", "Linux", Architecture.Arm64, "linux-arm64")]
    [InlineData("arch-x64", "Linux", Architecture.X64, "linux-x64")]
    [InlineData("alpine.3.22-x64", "Linux", Architecture.X64, "linux-musl-x64")]
    [InlineData("alpine.3.22-arm64", "Linux", Architecture.Arm64, "linux-musl-arm64")]
    // Another operating system keeps what .NET reports
    [InlineData("freebsd.14-x64", null, Architecture.X64, "freebsd.14-x64")]
    public void GivesThePortableRuntimeIdentifier(string runtimeIdentifier, string? operatingSystem, Architecture architecture, string expected)
    {
        var platform = operatingSystem != null ? OSPlatform.Create(operatingSystem) : (OSPlatform?)null;
        Assert.Equal(expected, PortableRuntimeIdentifier.Get(runtimeIdentifier, platform, architecture));
    }
}
