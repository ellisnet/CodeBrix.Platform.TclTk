using System;
using System.Collections.Generic;
using System.IO;

using CodeBrix.Platform.TkCanvas.Canvas;
using CodeBrix.Platform.TkCanvas.Layout;
using CodeBrix.Platform.TkCanvas.Rendering;
using CodeBrix.Platform.TkCanvas.Widgets;
using CodeBrix.Platform.TkCanvas.Windowing;

using SilverAssertions;
#if GRAPHICSCORE
using CodeBrix.GraphicsCore.Skia;
#else
using SkiaSharp;
#endif
using Xunit;

namespace CodeBrix.Platform.TkCanvas.Tests;

/// <summary>
/// The render pass on a canvas that is not its own: a host may hand it the
/// window's canvas, clipped to the host's place in it, and may record the
/// drawing and replay it later. So it must stay inside the clip - it starts
/// with a clear, and so does the canvas widget - and must draw the same through
/// a recording as directly.
/// </summary>
public class TkRendererTests
{
    private const int TreeWidth = 160;
    private const int TreeHeight = 120;

    private static TkWindow CreateTree()
    {
        TkWindow root = TkWindow.CreateRoot();
        root.SetForcedSize(TreeWidth, TreeHeight);
        root.Tree.Images.CreatePhoto("icon", new Dictionary<string, string>
        {
            { "-file", Path.Combine(AppContext.BaseDirectory, "Assets", "Images", "back.gif") },
        });

        TkWindow buttonWindow = root.CreateChild("b");
        new ButtonWidget(buttonWindow).Configure(new Dictionary<string, string> { { "-text", "Press" } });
        PackLayout.Configure(buttonWindow, new PackOptions { Side = Side.Top });

        TkWindow canvasWindow = root.CreateChild("c");
        var canvas = new CanvasWidget(canvasWindow);
        canvas.Configure(new Dictionary<string, string> { { "-background", "white" } });
        PackLayout.Configure(canvasWindow, new PackOptions { Fill = Fill.Both, Expand = true });
        canvas.Create("oval", new double[] { 10, 10, 60, 50 },
                new Dictionary<string, string> { { "-fill", "blue" } });
        canvas.Create("text", new double[] { 90, 30 },
                new Dictionary<string, string> { { "-text", "text" } });
        canvas.Create("image", new double[] { 130, 40 },
                new Dictionary<string, string> { { "-image", "icon" } });

        TkLayout.Update(root);
        return root;
    }

    private static SKBitmap Draw(int width, int height, Action<SKCanvas> draw)
    {
        var bitmap = new SKBitmap(width, height);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.Red);
            draw(canvas);
            canvas.Flush();
        }
        return bitmap;
    }

    [Fact]
    public void Render_leaves_everything_outside_the_canvas_clip_untouched()
    {
        //Arrange
        TkWindow root = CreateTree();
        var place = new SKRectI(30, 20, 130, 100); // smaller than the tree

        //Act
        using (SKBitmap bitmap = Draw(200, 160, canvas =>
        {
            canvas.Translate(place.Left, place.Top);
            canvas.ClipRect(new SKRect(0, 0, place.Width, place.Height));
            TkRenderer.Render(root, canvas);
        }))
        {
            //Assert
            int redInside = 0;
            int changedOutside = 0;
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    bool isRed = bitmap.GetPixel(x, y) == SKColors.Red;
                    if (place.Contains(x, y)) { redInside += isRed ? 1 : 0; }
                    else { changedOutside += isRed ? 0 : 1; }
                }
            }
            changedOutside.Should().Be(0);
            redInside.Should().Be(0);
        }
    }

    [Theory]
    [InlineData(1f)]
    [InlineData(1.5f)]
    public void Render_draws_the_same_through_a_recording_as_directly(float scale)
    {
        //Arrange
        TkWindow root = CreateTree();
        int width = (int)(TreeWidth * scale);
        int height = (int)(TreeHeight * scale);

        //Act
        using (var recorder = new SKPictureRecorder())
        {
            TkRenderer.Render(root, recorder.BeginRecording(new SKRect(0, 0, TreeWidth, TreeHeight)));
            using (SKPicture picture = recorder.EndRecording())
            using (SKBitmap direct = Draw(width, height, canvas =>
            {
                canvas.Scale(scale);
                TkRenderer.Render(root, canvas);
            }))
            using (SKBitmap replayed = Draw(width, height, canvas =>
            {
                canvas.Scale(scale);
                canvas.DrawPicture(picture);
            }))
            {
                //Assert
                replayed.Bytes.Should().Equal(direct.Bytes);
            }
        }
    }
}
