// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Runtime.InteropServices;

namespace Stride.Core.Assets;

/// <summary>
/// The portable runtime identifier of this process, such as <c>linux-x64</c>: packages put their native libraries under it,
/// and the tool packages are made for it.
/// </summary>
internal static class PortableRuntimeIdentifier
{
    /// <summary>Gets the portable runtime identifier of this process.</summary>
    /// <remarks>
    /// <see cref="RuntimeInformation.RuntimeIdentifier"/> can be another one: a .NET that a Linux distribution builds
    /// reports its own, such as <c>ubuntu.24.04-x64</c>, and no package has files for it.
    /// </remarks>
    public static string Current { get; } = Get(RuntimeInformation.RuntimeIdentifier, CurrentOperatingSystem(), RuntimeInformation.ProcessArchitecture);

    /// <summary>Gets the portable runtime identifier of a process whose .NET reports <paramref name="runtimeIdentifier"/>.</summary>
    /// <param name="operatingSystem">Windows, macOS or Linux; for any other, <paramref name="runtimeIdentifier"/> is kept.</param>
    internal static string Get(string runtimeIdentifier, OSPlatform? operatingSystem, Architecture architecture)
    {
        string os;
        if (operatingSystem == OSPlatform.Windows)
            os = "win";
        else if (operatingSystem == OSPlatform.OSX)
            os = "osx";
        else if (operatingSystem == OSPlatform.Linux)
            os = IsMusl(runtimeIdentifier) ? "linux-musl" : "linux";
        else
            return runtimeIdentifier;
        return $"{os}-{architecture.ToString().ToLowerInvariant()}";
    }

    // Microsoft's .NET for musl reports linux-musl-<arch>, and Alpine's own build alpine.<version>-<arch>.
    static bool IsMusl(string runtimeIdentifier)
        => runtimeIdentifier.StartsWith("linux-musl-", StringComparison.Ordinal) || runtimeIdentifier.StartsWith("alpine", StringComparison.Ordinal);

    static OSPlatform? CurrentOperatingSystem()
        => OperatingSystem.IsWindows() ? OSPlatform.Windows
        : OperatingSystem.IsMacOS() ? OSPlatform.OSX
        : OperatingSystem.IsLinux() ? OSPlatform.Linux
        : null;
}
