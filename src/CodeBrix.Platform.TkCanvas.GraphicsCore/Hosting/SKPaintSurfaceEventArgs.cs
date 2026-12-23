using System;

using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.Platform.TkCanvas.Hosting;

/// <summary>The surface to draw on, for <see cref="SKXamlCanvas.PaintSurface"/>.</summary>
internal sealed class SKPaintSurfaceEventArgs : EventArgs
{
    /// <summary>Creates the arguments for one surface.</summary>
    /// <param name="surface">The surface to draw on.</param>
    /// <param name="info">The surface's size and pixel format.</param>
    public SKPaintSurfaceEventArgs(SKSurface surface, SKImageInfo info)
    {
        Surface = surface;
        Info = info;
    }

    /// <summary>The surface to draw on.</summary>
    public SKSurface Surface { get; }

    /// <summary>The surface's size, in display pixels, and pixel format.</summary>
    public SKImageInfo Info { get; }
}
