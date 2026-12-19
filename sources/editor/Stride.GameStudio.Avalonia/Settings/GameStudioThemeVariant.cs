// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using Stride.Core;

namespace Stride.GameStudio.Avalonia.Settings;

/// <summary>
/// The theme variants of Game Studio (the <see cref="GameStudioEditorSettings.ThemeVariant"/> setting), as in the launcher.
/// </summary>
public enum GameStudioThemeVariant
{
    Dark,
    // The colors of the editor are tuned for the dark variant only
    [Display("Light (preview)")]
    Light,
    // The light or dark mode of the operating system
    [Display("Follow system")]
    System,
}
