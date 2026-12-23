using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;

using CodeBrix.GraphicsCore.Skia;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

using Windows.Graphics.Display;

using XamlCanvas = Microsoft.UI.Xaml.Controls.Canvas;

namespace CodeBrix.Platform.TkCanvas.Hosting;

/// <summary>
/// The XAML element <see cref="TkHostView"/> paints on: a CodeBrix.GraphicsCore
/// raster surface the size of the element in display pixels, presented through a
/// <see cref="WriteableBitmap"/> in the element's background brush. It carries
/// the name and the paint contract of the control the SkiaSharp flavour of this
/// library uses, so the shared <see cref="TkHostView"/> source compiles against
/// either; only what the host needs is here.
/// </summary>
internal sealed class SKXamlCanvas : XamlCanvas
{
    private const double UnscaledDpi = 96.0;

    private readonly Action _repaint;

    private DisplayInformation _display;

    // The frame: Skia draws into the pinned array, the bitmap takes a copy.
    // All four live and die together, and are kept while the size holds.
    private byte[] _pixels;
    private GCHandle _pixelsPin;
    private WriteableBitmap _bitmap;
    private SKPaintSurfaceEventArgs _frame;

    /// <summary>Creates the canvas; it paints once it has a size.</summary>
    public SKXamlCanvas()
    {
        _repaint = Repaint;

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        SizeChanged += OnSizeChanged;
        RegisterPropertyChangedCallback(VisibilityProperty, OnVisibilityChanged);
    }

    /// <summary>The display scale: display pixels per unit of the element's size.</summary>
    public double Dpi { get; private set; } = 1.0;

    /// <summary>Raised when the surface needs to be redrawn.</summary>
    public event EventHandler<SKPaintSurfaceEventArgs> PaintSurface;

    /// <summary>
    /// Redraws and presents the surface: at once on the UI thread, queued to it
    /// from any other.
    /// </summary>
    public void Invalidate()
    {
        if (DispatcherQueue.HasThreadAccess)
        {
            Repaint();
        }
        else
        {
            DispatcherQueue.TryEnqueue(() => _repaint());
        }
    }

    private void OnLoaded(object sender, RoutedEventArgs args)
    {
        // Loaded can repeat without an Unloaded between (a move in the tree).
        if (_display == null)
        {
            _display = DisplayInformation.GetForCurrentView();
            _display.DpiChanged += OnDpiChanged;
        }
        OnDpiChanged(_display, null);
    }

    private void OnUnloaded(object sender, RoutedEventArgs args)
    {
        // The Unloaded of a move can arrive after the Loaded that followed it.
        if (IsLoaded) { return; }

        if (_display != null)
        {
            _display.DpiChanged -= OnDpiChanged;
            _display = null;
        }
        ReleaseFrame();
    }

    private void OnDpiChanged(DisplayInformation sender, object args)
    {
        Dpi = sender.LogicalDpi / UnscaledDpi;
        Invalidate();
    }

    private void OnSizeChanged(object sender, SizeChangedEventArgs args)
    {
        Invalidate();
    }

    private void OnVisibilityChanged(DependencyObject sender, DependencyProperty property)
    {
        Invalidate();
    }

    private void Repaint()
    {
        if (Visibility != Visibility.Visible) { return; }

        int width = (int)(ActualWidth * Dpi);
        int height = (int)(ActualHeight * Dpi);
        if (width < 1 || height < 1) { return; }

        EnsureFrame(width, height);

        // The surface outlives the frame, so its canvas state is reset by hand.
        SKCanvas canvas = _frame.Surface.Canvas;
        canvas.RestoreToCount(1);
        canvas.ResetMatrix();

        PaintSurface?.Invoke(this, _frame);
        _frame.Surface.Flush();

        _pixels.CopyTo(0, _bitmap.PixelBuffer, 0, _pixels.Length);
        _bitmap.Invalidate();
    }

    private void EnsureFrame(int width, int height)
    {
        if (_frame != null && _frame.Info.Width == width && _frame.Info.Height == height) { return; }

        ReleaseFrame();

        // The layout of a WriteableBitmap's pixel buffer.
        var info = new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
        _pixels = new byte[info.BytesSize];
        _pixelsPin = GCHandle.Alloc(_pixels, GCHandleType.Pinned);
        _frame = new SKPaintSurfaceEventArgs(
                SKSurface.Create(info, _pixelsPin.AddrOfPinnedObject(), info.RowBytes), info);
        _bitmap = new WriteableBitmap(width, height);

        Background = new ImageBrush
        {
            ImageSource = _bitmap,
            AlignmentX = AlignmentX.Left,
            AlignmentY = AlignmentY.Top,
            Stretch = Stretch.Fill
        };
    }

    private void ReleaseFrame()
    {
        if (_frame == null) { return; }

        _frame.Surface.Dispose();
        _frame = null;
        _pixelsPin.Free();
        _pixels = null;
        _bitmap = null;
    }
}
