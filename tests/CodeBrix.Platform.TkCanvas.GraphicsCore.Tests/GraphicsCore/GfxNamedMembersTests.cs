using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using CodeBrix.GraphicsCore.Skia;
using CodeBrix.Platform.TkCanvas.Fonts;
using CodeBrix.Platform.TkCanvas.Rendering;

using SilverAssertions;

using Xunit;

namespace CodeBrix.Platform.TkCanvas.Tests.GraphicsCore;

/// <summary>
/// The GraphicsCore flavour's own public names: a member that the SkiaSharp
/// flavour names after a SkiaSharp type is named after the CodeBrix.GraphicsCore
/// type here.
/// </summary>
public class GfxNamedMembersTests
{
    [Fact]
    public void GetGfxFont_returns_the_font_that_measurement_uses()
    {
        //Arrange
        var fonts = new FontManager();
        TkFont font = fonts.Parse("Courier -14 bold");

        //Act
        using (GfxFont gfxFont = fonts.GetGfxFont(font))
        using (GfxFont shared = fonts.GetSkFont(font))
        {
            //Assert
            gfxFont.Size.Should().Be(14f);
            gfxFont.Typeface.Should().BeSameAs(shared.Typeface);
            gfxFont.MeasureText("Tk").Should().Be(shared.MeasureText("Tk"));
        }
    }

    [Fact]
    public void GetGfxFont_rejects_a_null_font()
    {
        //Arrange
        var fonts = new FontManager();

        //Act
        Action act = () => fonts.GetGfxFont(null);

        //Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void No_public_name_is_built_on_a_skiasharp_type_name()
    {
        //Arrange
        const BindingFlags declared = BindingFlags.Public | BindingFlags.NonPublic
                | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Type[] types = typeof(TkRenderer).Assembly.GetExportedTypes();

        //Act
        List<string> names = types.Select(type => type.Name)
                .Concat(types.SelectMany(type => type.GetMembers(declared))
                        .Where(IsVisibleOutside)
                        .Select(member => member.DeclaringType.Name + "." + member.Name))
                .Where(name => name.Contains("SK", StringComparison.Ordinal)
                        || name.Contains("SkFont", StringComparison.Ordinal)
                        || name.Contains("Skia", StringComparison.Ordinal))
                .ToList();

        //Assert
        names.Should().BeEmpty();
    }

    private static bool IsVisibleOutside(MemberInfo member)
    {
        switch (member)
        {
            case MethodBase method:
                return method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly;
            case FieldInfo field:
                return field.IsPublic || field.IsFamily || field.IsFamilyOrAssembly;
            case PropertyInfo property:
                return property.GetAccessors(true).Any(IsVisibleOutside);
            case EventInfo ev:
                return ev.AddMethod != null && IsVisibleOutside(ev.AddMethod);
            default:
                return false;
        }
    }
}
