using CodeBrix.GraphicsCore.Skia;
using CodeBrix.Platform.TkCanvas.Rendering;
using CodeBrix.Platform.TkCanvas.Windowing;
using CodeBrix.Platform.UI.Graphics;

using Microsoft.UI.Xaml;

using Windows.Foundation;

namespace CodeBrix.Platform.TkCanvas.Hosting;

/// <summary>
/// The surface that draws straight on the window: CodeBrix.Platform hands it
/// the canvas of the window's own renderer, so there is no bitmap and no copy,
/// and the drawing runs on the GPU when the window is rendered with it. The
/// canvas arrives clipped to the element and already scaled to the display.
/// <para>
/// Compiled only with the TkCanvasUsePlatformCanvasElement property - see the
/// project file.
/// </para>
/// </summary>
internal sealed class TkElementSurface : SKCanvasElement, ITkHostSurface
{
    private readonly TkWindow _root;

    // The drawing commands of the last paint (no pixels).
    private SKPicture _picture;

    /// <summary>Creates the surface.</summary>
    /// <param name="root">The root window of the tree to draw.</param>
    public TkElementSurface(TkWindow root)
    {
        _root = root;
    }

    /// <inheritdoc/>
    public FrameworkElement Element
    {
        get { return this; }
    }

    /// <summary>
    /// Has the tree drawn again with the window's next frame. The element's own
    /// method belongs to the UI thread; from any other the call is queued to it.
    /// </summary>
    void ITkHostSurface.Invalidate()
    {
        if (DispatcherQueue.HasThreadAccess)
        {
            Invalidate();
        }
        else
        {
            DispatcherQueue.TryEnqueue(Invalidate);
        }
    }

    /// <inheritdoc/>
    protected override void RenderOverride(SKCanvas canvas, Size area)
    {
        // A frame can fall between a change to the tree and the layout pass that
        // is queued for it, for example while a script runs one command after
        // the other. The tree is half-changed then, so the last picture is shown
        // once more; the layout pass always asks for a repaint when it is done.
        if (_picture == null || !_root.Tree.Scheduler.IsRelayoutPending)
        {
            using (var recorder = new SKPictureRecorder())
            {
                TkRenderer.Render(_root, recorder.BeginRecording(
                        new SKRect(0, 0, (float)area.Width, (float)area.Height)));
                SKPicture previous = _picture;
                _picture = recorder.EndRecording();
                if (previous != null) { previous.Dispose(); }
            }
        }
        canvas.DrawPicture(_picture);
    }
}
