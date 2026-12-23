using CodeBrix.Platform.TkCanvas.Rendering;
using CodeBrix.Platform.TkCanvas.Windowing;

using Microsoft.UI.Xaml;

#if GRAPHICSCORE
using CodeBrix.GraphicsCore.Skia;
#else
using SkiaSharp;
using SkiaSharp.Views.Windows;
#endif

namespace CodeBrix.Platform.TkCanvas.Hosting;

/// <summary>
/// The surface that draws on the CPU: an <see cref="SKXamlCanvas"/>, which
/// paints into a bitmap of its own and shows a copy of it.
/// </summary>
internal sealed class TkBitmapSurface : ITkHostSurface
{
    private readonly SKXamlCanvas _canvas;
    private readonly TkWindow _root;

    /// <summary>Creates the surface.</summary>
    /// <param name="root">The root window of the tree to draw.</param>
    public TkBitmapSurface(TkWindow root)
    {
        _root = root;
        _canvas = new SKXamlCanvas();
        _canvas.PaintSurface += OnPaintSurface;
    }

    /// <inheritdoc/>
    public FrameworkElement Element
    {
        get { return _canvas; }
    }

    /// <inheritdoc/>
    public void Invalidate()
    {
        _canvas.Invalidate();
    }

    private void OnPaintSurface(object sender, SKPaintSurfaceEventArgs args)
    {
        // This canvas is in display pixels, the tree in the element's units.
        SKCanvas canvas = args.Surface.Canvas;
        if (_canvas.Dpi != 1.0)
        {
            canvas.Scale((float)_canvas.Dpi);
        }
        TkRenderer.Render(_root, canvas);
    }
}
