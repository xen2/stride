// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.
using System.Reflection;
using System.Windows.Media;
using System.Windows.Threading;

namespace Stride.GameStudio.AutoTesting;

/// <summary>
/// Synchronizes with the thread on which WPF draws and presents its windows.
/// </summary>
internal static class WpfRenderThread
{
    // WPF has no public API for this: the dispatcher only tells when the drawing commands were sent.
    private static readonly Type MediaContextType =
        typeof(CompositionTarget).Assembly.GetType("System.Windows.Media.MediaContext", throwOnError: true)!;

    private static readonly MethodInfo FromMethod =
        MediaContextType.GetMethod("From", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public, [typeof(Dispatcher)])
        ?? throw new MissingMethodException(MediaContextType.FullName, "From");

    private static readonly MethodInfo CompleteRenderMethod =
        MediaContextType.GetMethod("CompleteRender", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public, [])
        ?? throw new MissingMethodException(MediaContextType.FullName, "CompleteRender");

    /// <summary>
    /// Sends the pending drawing commands of the current dispatcher, and blocks until the render thread has processed them.
    /// </summary>
    public static void CompleteRender() =>
        CompleteRenderMethod.Invoke(FromMethod.Invoke(null, [Dispatcher.CurrentDispatcher]), null);
}
