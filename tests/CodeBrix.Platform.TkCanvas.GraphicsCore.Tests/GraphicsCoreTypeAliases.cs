// The source files this project shares with the SkiaSharp project are written with SkiaSharp's type names.
// These aliases map the names they use onto the CodeBrix.GraphicsCore types, which are named Gfx... instead.
// This file is a deliberate exception to the "no global usings" convention. Keep it to the names the shared
// files use; files that belong to this project alone use the Gfx... names directly.

global using SKBitmap = CodeBrix.GraphicsCore.Skia.GfxBitmap;
global using SKCanvas = CodeBrix.GraphicsCore.Skia.GfxCanvas;
global using SKColor = CodeBrix.GraphicsCore.Skia.GfxColor;
global using SKColors = CodeBrix.GraphicsCore.Skia.GfxColors;
global using SKFont = CodeBrix.GraphicsCore.Skia.GfxFont;
global using SKImage = CodeBrix.GraphicsCore.Skia.GfxImage;
global using SKImageInfo = CodeBrix.GraphicsCore.Skia.GfxImageInfo;
global using SKPicture = CodeBrix.GraphicsCore.Skia.GfxPicture;
global using SKPictureRecorder = CodeBrix.GraphicsCore.Skia.GfxPictureRecorder;
global using SKRect = CodeBrix.GraphicsCore.Skia.GfxRect;
global using SKRectI = CodeBrix.GraphicsCore.Skia.GfxRectI;
global using SKSurface = CodeBrix.GraphicsCore.Skia.GfxSurface;
