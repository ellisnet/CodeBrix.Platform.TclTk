using CodeBrix.Platform.TkCanvas.Rendering;

using Microsoft.UI.Xaml;

namespace CodeBrix.Platform.TkCanvas.Hosting;

/// <summary>
/// What <see cref="TkHostView"/> shows the Tk tree on: a XAML element that
/// draws the tree with <see cref="TkRenderer"/>. Each implementation takes the
/// tree's root window in its constructor.
/// <para>
/// The tree is drawn in the ELEMENT'S OWN UNITS, whatever the display scale:
/// that is what the tree and the pointer positions routed to it are in. An
/// implementation whose canvas counts display pixels scales it first; the host
/// never scales.
/// </para>
/// <para>
/// When the drawing runs is up to the implementation: at once inside
/// <see cref="Invalidate"/>, or later with the window's next frame. So nothing
/// may count on the picture being drawn when <see cref="Invalidate"/> returns.
/// </para>
/// </summary>
internal interface ITkHostSurface
{
    /// <summary>The element to place in the host; it also receives the pointer input.</summary>
    FrameworkElement Element { get; }

    /// <summary>Asks for the tree to be drawn again. Callable from any thread.</summary>
    void Invalidate();
}
