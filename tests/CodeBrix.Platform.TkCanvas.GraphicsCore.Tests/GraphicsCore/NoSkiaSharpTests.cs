using System;
using System.IO;
using System.Linq;
using System.Reflection;

using CodeBrix.Platform.TkCanvas.Rendering;

using SilverAssertions;

using Xunit;

namespace CodeBrix.Platform.TkCanvas.Tests.GraphicsCore;

/// <summary>
/// Holds the GraphicsCore flavour to its reason for existing: it draws with
/// CodeBrix.GraphicsCore, and nothing it references or brings along is SkiaSharp.
/// </summary>
public class NoSkiaSharpTests
{
    [Fact]
    public void Library_references_graphicscore_and_no_skiasharp_assembly()
    {
        //Arrange
        Assembly library = typeof(TkRenderer).Assembly;

        //Act
        string[] references = library.GetReferencedAssemblies().Select(name => name.Name).ToArray();

        //Assert
        library.GetName().Name.Should().Be("CodeBrix.Platform.TkCanvas.GraphicsCore");
        references.Should().Contain("CodeBrix.GraphicsCore");
        references.Where(IsSkiaSharp).Should().BeEmpty();
    }

    [Fact]
    public void Dependency_closure_contains_no_skiasharp_file()
    {
        //Arrange
        string directory = AppContext.BaseDirectory;

        //Act
        string[] files = Directory.GetFiles(directory, "*", SearchOption.AllDirectories)
                .Select(Path.GetFileName)
                .ToArray();

        //Assert
        files.Should().Contain("CodeBrix.GraphicsCore.dll");
        files.Where(IsSkiaSharp).Should().BeEmpty();
    }

    // The managed packages (SkiaSharp*, HarfBuzzSharp*, *.SkiaSharp.Views) and
    // their natives (libSkiaSharp, libHarfBuzzSharp).
    private static bool IsSkiaSharp(string name)
    {
        return name.Contains("SkiaSharp", StringComparison.OrdinalIgnoreCase)
                || name.Contains("HarfBuzzSharp", StringComparison.OrdinalIgnoreCase);
    }
}
