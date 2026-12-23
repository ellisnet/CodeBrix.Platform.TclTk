using System.Runtime.CompilerServices;

//Each flavour opens its internals to its own test suite.
#if GRAPHICSCORE
[assembly: InternalsVisibleTo("CodeBrix.Platform.TkCanvas.GraphicsCore.Tests")]
#else
[assembly: InternalsVisibleTo("CodeBrix.Platform.TkCanvas.Tests")]
#endif
