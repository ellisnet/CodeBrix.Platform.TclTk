================================================================================
MAINTAINER-README: CodeBrix.Platform.TclTk
Notes for people and agents MAINTAINING this repository — not for package consumers
================================================================================

PURPOSE AND SCOPE
=================
This repository produces a package family for running Tcl — and
classic Tk user interfaces — inside .NET / CodeBrix.Platform applications.
The packages publish together, at ONE shared version, in one event.
.TkCanvas (SkiaSharp) is not among them at present: see THE SKIASHARP
TKCANVAS PROJECTS below.

  PackageId                                          Project                              Consumer doc
  -------------------------------------------------  -----------------------------------  ---------------------------------------------------
  CodeBrix.Platform.TclTk.BsdLicenseForever          src/CodeBrix.Platform.TclTk          AGENT-README.txt (repo root)
  CodeBrix.Platform.TclTk.Extras.BsdLicenseForever   src/CodeBrix.Platform.TclTk.Extras   src/CodeBrix.Platform.TclTk.Extras/AGENT-README.txt
  CodeBrix.Platform.TkCanvas.BsdLicenseForever       src/CodeBrix.Platform.TkCanvas       src/CodeBrix.Platform.TkCanvas/AGENT-README.txt
  CodeBrix.Platform.TkCanvas.GraphicsCore.BsdLicenseForever
                                                     src/CodeBrix.Platform.TkCanvas.GraphicsCore
                                                                                          src/CodeBrix.Platform.TkCanvas.GraphicsCore/AGENT-README.txt

  * .TclTk    — the managed Tcl interpreter (ported engine; BSD-2-Clause,
                Tcl-licensed half disclosed in THIRD-PARTY-NOTICES.txt).
  * .Extras   — original CodeBrix code: tclsqlite-compatible "sqlite3"
                over CodeBrix.Sqlite and the pdf4tcl command surface over
                CodeBrix.PdfDocuments (BSD-2-Clause).
  * .TkCanvas — original CodeBrix code: the Tk widget toolkit on SkiaSharp,
                the CodeBrix.Platform host control, and the Tcl command
                bridge (BSD-2-Clause).
  * .TkCanvas.GraphicsCore — the same toolkit on CodeBrix.GraphicsCore, with
                no SkiaSharp anywhere in its dependencies (BSD-2-Clause).

TWO FLAVOURS OF TKCANVAS, ONE SET OF SOURCES. The GraphicsCore project has
the sources of src/CodeBrix.Platform.TkCanvas LINKED into it (never copied)
and compiles them with the GRAPHICSCORE symbol, which switches their
"using SkiaSharp;" to "using CodeBrix.GraphicsCore.Skia;", selects the surface
TkHostView paints on, and gives a public member named after a SkiaSharp type its
Gfx name (next paragraph).
A new file that names SK* types needs the same #if GRAPHICSCORE using block
as its neighbours; never write a type as SkiaSharp.SKxxx. The project's own
source, in Hosting/, is that surface. The test projects are paired the same
way. A change to the shared files is a change to BOTH packages.

NAMES IN THE SHARED FILES. The same types are SK... in SkiaSharp and Gfx... in
CodeBrix.GraphicsCore. Shared files are written with SkiaSharp's names, and
GraphicsCoreTypeAliases.cs in the GraphicsCore project, and another in its test
project, map each name to the CodeBrix.GraphicsCore type:
  * A shared file that starts to use another SK* type needs one more alias
    line. Keep the lists to the names in use.
  * Files that belong to the GraphicsCore projects alone use the Gfx names.
  * A public member named after a SkiaSharp type is public under its Gfx name
    in the GraphicsCore flavour, with an internal forwarder under the SkiaSharp
    name for the shared callers (FontManager.GetSkFont / GetGfxFont). A test
    fails if a public name with SK in it comes back.
  * The rename tool of the CodeBrix.GraphicsCore repository (tools/gfx-rename)
    leaves the shared files and the alias files alone, but not the text about
    SkiaSharp's names in the documents: read what it changes there.

WHAT TkHostView PAINTS ON is behind the internal ITkHostSurface (shared
Hosting/): a XAML element that draws the tree, and an Invalidate. The surface
applies the display scale where its canvas needs it, never the host. Nothing
may rely on the picture being drawn when Invalidate returns.
Each flavour has its own implementation:
  * GraphicsCore: TkElementSurface (that project's Hosting/), a
    GfxCanvasElement of CodeBrix.Platform, which hands it the canvas of the
    window's own renderer — the GPU where the window is drawn with it, no
    bitmap and no copy, drawn with the next frame. While a layout pass is
    waiting it shows its last picture again instead of a half-changed tree.
  * SkiaSharp: TkBitmapSurface (shared Hosting/) over the SKXamlCanvas of the
    CodeBrix.Platform.SkiaSharp.Views package: CPU drawing into a bitmap,
    copied on every repaint. The GraphicsCore project excludes that file.

THE SKIASHARP TKCANVAS PROJECTS ARE COMMENTED OUT OF THE ROOT .slnx, on
purpose: src/CodeBrix.Platform.TkCanvas and its .Tests are not built, tested or
published with the solution, and their package pins are not kept up with it.
They belong to the CodeBrix.Platform packages that draw with SkiaSharp. The
folders must stay — they are where the shared sources, tests and fixtures
live. Leave the .slnx lines commented out.

THE SAMPLES REFERENCE THE GRAPHICSCORE FLAVOUR, by project reference. The
CodeBrix.Platform version stands in the GraphicsCore project and in the samples'
.Core and head projects: change it in all of them together
(grep -rn "CodeBrix.Platform\.\(Apache\|Runtime\)" --include=*.csproj).

README-INDEX.txt maps every README file in the repository.

REPOSITORY LAYOUT
=================
    CodeBrix.Platform.TclTk.slnx     the solution: the src projects, the test
                                     projects under /Tests/ (see the note on
                                     the commented-out pair above), and the
                                     "Solution Items" folder — the authored docs
                                     plus the build config: .gitattributes,
                                     .gitignore, AGENT-README.txt, EXTRAS-README.txt,
                                     global.json, icon-codebrix-128.png, LICENSE,
                                     LICENSE-MODIFICATIONS.txt, MAINTAINER-README.txt,
                                     README-INDEX.txt, README.md,
                                     THIRD-PARTY-NOTICES.txt
    src/CodeBrix.Platform.TclTk/     the interpreter. Ported layout is kept
                                     verbatim: Components/{Public,Private},
                                     Interfaces/{Public,Private}, Containers/
                                     {Public,Private}, Commands, SubCommands,
                                     Functions, Operators, Hosts, Plugins,
                                     Policies, Packages, Procedures, Lambdas,
                                     Objects, ObjectTypes, Resolvers, Traces,
                                     Wrappers, Tests (the engine's own [test]
                                     plugin), Encodings, Comparers, Attributes,
                                     Diagnostics, Generated, lib/ (the embedded
                                     script library: lib/TclTk1.0/*.tcltk and
                                     lib/Test1.0), Resources/ (.resx carrying
                                     the library, loader.tcltk, syntax.tsv,
                                     DefaultTrustValues.txt, ...)
    src/CodeBrix.Platform.TclTk.Extras/   TclTkExtras.cs (the only public
                                     type), Sqlite/ and Pdf/ command classes
    src/CodeBrix.Platform.TkCanvas/  Canvas/, Events/, Hosting/, Layout/,
                                     Widgets/, Windowing/, Xaml/, Tcl/ (the
                                     command bridge), Theming, Fonts, Images
    src/CodeBrix.Platform.TkCanvas.GraphicsCore/  the GraphicsCore flavour:
                                     project file, AGENT-README.txt, the
                                     type aliases and its own Hosting/
                                     folder; the rest is linked
    tests/CodeBrix.Platform.TclTk.Tests/         interpreter tests
    tests/CodeBrix.Platform.TclTk.Extras.Tests/  sqlite3 / pdf4tcl / .drn
                                     compatibility tests; Assets/ holds
                                     sample.drn and test fonts
    tests/CodeBrix.Platform.TkCanvas.Tests/      toolkit tests; Assets/
                                     {LayoutOracle,CanvasOracle,BindOracle,
                                     ThemingOracle,Images} hold the vendored
                                     oracle fixtures; Oracle/ holds the
                                     scenario parsers
    tests/CodeBrix.Platform.TkCanvas.GraphicsCore.Tests/  the same suite and
                                     fixtures, linked, against the
                                     GraphicsCore flavour; GraphicsCore/
                                     holds its own tests (no SkiaSharp in
                                     the references or the output)
    samples/DRAKON.Brix/             reference consumer application (see
                                     EXTRAS-README.txt)
    samples/TkCanvas_Testing/        XAML-declared Tk UI smoke app (see
                                     EXTRAS-README.txt)
    tools/layout-oracle/             dev-only fixture capture scripts (see
                                     EXTRAS-README.txt)
    Every packable project sits under the case-sensitive src/ folder; tests
    under tests/; samples under samples/. The root carries
    icon-codebrix-128.png, which every package embeds as PackageIcon.

BUILDING
========
    dotnet build CodeBrix.Platform.TclTk.slnx

  * Target framework net10.0 only, family-wide; no multi-targeting.
  * The interpreter project (src/CodeBrix.Platform.TclTk) has several
    load-bearing settings you must not "clean up":
      - <AssemblyTitle>TclTk</AssemblyTitle> MUST stay the single token
        "TclTk": the engine derives its base package name — hence the
        embedded script-library directory "lib/TclTk<major>.<minor>" and
        the ".tcltk" script extension — from the assembly title at
        runtime. A dotted title breaks interpreter startup (init.tcltk
        not found).
      - GenerateAssemblyInfo=true and a non-zero AssemblyVersion are
        required: the library directory name also derives from the
        assembly version at runtime. The ported Properties/AssemblyInfo.cs
        is excluded from compilation (it carried a wildcard version).
      - EnableDefaultEmbeddedResourceItems=false; every embedded resource
        is declared explicitly with a LogicalName (messages.resx,
        library.resx, packages.resx, loader.tcltk, syntax.tsv,
        DefaultTrustValues.txt, WellKnownAssemblyFilePluginNames.tsv).
        library.resx / packages.resx reference lib/TclTk1.0/*.tcltk via
        ResXFileRef links.
      - DefineConstants: the cross-platform "core" symbol set (TCLTK,
        USE_NAMESPACES, UNIX, SHELL, CONSOLE, THREADING, DEBUGGER*,
        NOTIFY*, *_CACHE, NATIVE (runtime-guarded Unix support), TCL,
        TCL_KITS, TCL_THREADED, TCL_THREADS, TCL_UNICODE — so the native
        Tcl bridge (TclApi/TclBridge/TclThread, ITclManager and the [tcl]
        command) IS compiled in; it stays dormant unless a script or a
        caller asks it to load a native Tcl library, and no test covers
        it, ...). USE_NAMESPACES is REQUIRED: it ORs
        CreateFlags.UseNamespaces into CreateFlags.CommonUse, and without
        it "namespace eval foo { proc bar ... }" silently defines ::bar.
      - AllowUnsafeBlocks=true.
      - Compile Remove: NativeConsole.cs, KeyOps.cs, FormOps.cs,
        StatusFormOps.cs, Interfaces/Public/KeyEventManager.cs (Windows
        console / WinForms only), WinTrustMono.cs (needs Mono.Security),
        Properties/AssemblyInfo.cs.
      - GenerateDocumentationFile=false and a long NoWarn list (1591 plus
        the SYSLIB*/CS0612/CS0618/CS0672 obsolete-API families, CA1416,
        CS0162/CS0164/CS0649/CS8073/CS9191/CA2022/CA2259, CS8981) — the
        sanctioned situational exception for this large fidelity port
        (precedent: CodeBrix.AssemblyTools, CodeBrix.Platform.OpenGL).
        These are the ONLY suppressions in the family; .Extras and
        .TkCanvas ship XML docs and have no suppressions.
  * .Extras references CodeBrix.Sqlite.ApacheLicenseForever and
    CodeBrix.PdfDocuments.MitLicenseForever. .TkCanvas references
    SkiaSharp, CodeBrix.Imaging.ApacheLicenseForever (core, NOT .Drawing —
    TkCanvas must remain the single owner of the SkiaSharp stack),
    CodeBrix.Platform.ApacheLicenseForever,
    CodeBrix.Platform.SkiaSharp.Views.MitLicenseForever and three font
    packages — CodeBrix.Platform.Fonts.RobotoMono.OflLicenseForever,
    CodeBrix.Platform.Fonts.Roboto.OflLicenseForever and
    CodeBrix.Platform.Fonts.Merriweather.OflLicenseForever. Its SkiaSharp
    pin follows the CodeBrix family's, not CodeBrix.Platform's; while the two
    differ, CodeBrix.Platform's build check (UNOB0002) rejects the project.
    .TkCanvas.GraphicsCore references the same packages with
    CodeBrix.GraphicsCore.ApacheLicenseForever in place of the two SkiaSharp
    ones. Its CodeBrix.GraphicsCore pin is the version its CodeBrix.Platform
    package depends on; the CodeBrix.GraphicsCore platform packages in the
    test projects (this one's and the DRAKON.Brix sample's) carry the same
    version. An application gets those natives from its platform head.
  * PACKAGED FONTS ONLY, and the three references are load-bearing.
    .TkCanvas renders every glyph from the font files those packages ship
    and never from an operating-system font, so a Tk program measures and
    looks identical on every machine; system fonts are reachable only
    through the opt-in FontManager.AllowSystemFontFallback (default false).
    A missing PRIMARY .ttf is fatal — FontManager throws
    InvalidOperationException (MissingPackagedFont, Fonts/FontManager.cs)
    naming the file and both ways out; a missing FALLBACK face is skipped.
    Note the odd-looking one: the monospace primary is NOTO SANS MONO,
    which arrives inside the RobotoMono package (a bundle of monospace
    families) — NOT Roboto Mono, whose advance rounds to a different cell
    width on Windows than on Linux. There is no NotoSansMono package, so
    the RobotoMono reference must stay. The full rules, the fallback
    chains and the measured coverage numbers are in the FONTS section of
    src/CodeBrix.Platform.TkCanvas/AGENT-README.txt.
  * The host-integration layer (TkHostView, dispatcher/clipboard bridges,
    the hidden-input-element IME sink) lives INSIDE .TkCanvas by decision;
    there is no separate host package.
  * Diagnostic builds: -p:TclTkExtraDefines=PERFORMANCE_DIAGNOSIS adds
    extra symbols to .TclTk and .TkCanvas. It must be empty for shipped
    builds.

TESTING
=======
    dotnet test CodeBrix.Platform.TclTk.slnx

  * The repo-root global.json is what makes that command find tests: it
    selects the Microsoft.Testing.Platform runner
    ("test": { "runner": "Microsoft.Testing.Platform" }), beside the SDK
    selection. Do not delete it — without it the current SDK discovers no
    tests in these projects and reports success on zero tests. It is a
    Solution Items entry so it stays visible in the IDE.
  * The test projects reference Microsoft.NET.Test.Sdk, xunit.v3,
    xunit.runner.visualstudio and SilverAssertions, plus the native
    libraries the TkCanvas suites draw with (SkiaSharp.NativeAssets.Linux,
    or the CodeBrix.GraphicsCore platform packages). No coverage
    collector package is referenced; there is no coverage step in this
    repo.
  * xUnit v3 + SilverAssertions ("x.Should()...") in every test
    project; xunit.runner.json in each sets parallelizeTestCollections
    = false, parallelizeAssembly = false, maxParallelThreads = 1. The
    ported engine keeps heavy process-global state, so tests MUST run
    strictly sequentially — concurrent interpreter creation races/crashes.
  * The interpreter suite's shared helpers are in TclTkTest.cs
    (CreateInterpreter, Eval, TryEval, EvalOnce, EvalOnceError). Setting
    the environment variable TCLTK_TEST_BOOLEAN_MODE=TclshCompat runs the
    ENTIRE suite in TclshCompat mode — a diagnostic pass to surface tests
    that fail for reasons other than asserting the old "True"/"False"
    rendering.
  * Oracle discipline: every expected value in the interpreter and
    toolkit tests was probed on real tclsh/wish 8.6.16 (Debian). The
    behavior fixtures are VENDORED under the test projects' Assets/
    folders; tests never invoke the real tools. Geometry (pack/grid),
    canvas coords/bbox/find, bind dispatch, theming derivation and GIF
    pixel decoding compare byte-for-byte against those fixtures.
  * Regenerating oracle fixtures (only when scenarios change or a newer
    Tk becomes the reference) uses tools/layout-oracle/ — see
    EXTRAS-README.txt. Canvas scenarios must not contain text items
    (font-dependent geometry would make fixtures machine-specific).
  * Interpreter test files map to feature areas: InterpreterSmokeTests,
    InterpreterLifecycleAndErrorTests, InterpreterVariableTests,
    InterpreterEvaluationTests, BooleanResultModeTests,
    ProductionModeTests, CacheParsedScriptsTests, TraceCommandTests,
    TailcallCommandTests, ArgumentExpansionTests, BinaryFormatTests,
    BinaryScanTests, BinaryEncodeDecodeTests, VariableLinkLifetimeTests.
    Extras: Sqlite3CommandTests, SqliteHandleCommandTests,
    SqlParameterScannerTests, Pdf4Tcl*Tests, DrakonDrnCompatibilityTests,
    TclTkExtrasTests. TkCanvas: *OracleTests (pack/canvas/bind/theming),
    per-area widget/layout/event/font/image/menu/dialog/scheduler/style
    tests, TkTclBridgeTests, TkBootstrapTests, the bridge-dispatch tests
    (VariableLinksTests, MenuDispatchTests, WidgetDispatchTests),
    TkKeyMapperTests and WindowingSystemModeTests.
  * Windowing system in tests: a widget tree's windowing system ("x11",
    "aqua", "win32") is fixed by the first TkTclBridge registered on it
    (WindowingSystemMode: HostNative, or the X11 opt-out) and decides the
    Command/Mod1/Option modifier names, the %s encoding, the host
    Command-key mapping and "tk windowingsystem". The host is derived from
    the OS; tests inject another one through the internal
    TkWindowingSystem.HostOverride (Events/TkWindowingSystem.cs) BEFORE
    creating the tree and MUST reset it to null afterwards
    (WindowingSystemModeTests). Pattern, %s and key-mapper rules take the
    system explicitly, so their tests need no global state.
  * Approximate size (grep of [Fact]/[Theory] attributes): interpreter
    ~175 test methods (+~310 inline cases), Extras ~100, TkCanvas ~340
    (+~50 inline cases).
  * The DRAKON.Brix sample has its own test project
    (samples/DRAKON.Brix/tests/libs/DRAKON.Brix.TclBridge.Tests:
    DrakonRuntimeTests, DrnFileOpenTests, ProfileOpenTests) that boots the
    real DRAKON Editor Tcl headlessly (DrakonRuntime.StartDirect) — it is
    part of samples/DRAKON.Brix/DRAKON.Brix.slnx, not the root slnx.

PACKAGING AND PUBLISHING
========================
  * GeneratePackageOnBuild=true in every packable project; every
    build produces a fresh .nupkg.
  * Version scheme (every project): date-stamped, auto-incrementing
    1.<x>.<y>.<z> derived from UTC now — x = whole years since
    _VersionBaseYear (2026), y = day of year (1-based), z = minute of day
    (0..1439). Strictly increasing over time; NOT SemVer (major pinned to
    1, minor encodes the year). Two builds in the same UTC minute produce
    the same version — never publish two packages from within one minute.
    To re-baseline the minor number change _VersionBaseYear.
  * FAMILY SHIP RULE: the packages of this repository publish together at
    ONE shared version in ONE event. Because the minute field can drift
    across projects built in different UTC minutes, the pack/publish
    driver must stamp them all with the same version. Spot-check the
    packed DLL versions before pushing.
  * What ships in each nupkg: the assembly, icon-codebrix-128.png,
    README.md (PackageReadmeFile), THIRD-PARTY-NOTICES.txt, and the
    package's AGENT-README:
      - .TclTk packs the repo-root AGENT-README.txt.
      - .Extras packs src/CodeBrix.Platform.TclTk.Extras/AGENT-README.txt.
      - .TkCanvas packs src/CodeBrix.Platform.TkCanvas/AGENT-README.txt.
      - .TkCanvas.GraphicsCore packs
        src/CodeBrix.Platform.TkCanvas.GraphicsCore/AGENT-README.txt. The
        two TkCanvas files describe one API: a change to one belongs in
        the other.
    Keep each AGENT-README about exactly its own package; the root file
    carries only a catalogue line for each of the others.
  * .TkCanvas ALSO packs an MSBuild file:
    src/CodeBrix.Platform.TkCanvas/buildTransitive/net10.0/
    CodeBrix.Platform.TkCanvas.BsdLicenseForever.targets, packed to
    buildTransitive\net10.0\ so NuGet auto-imports it into consuming
    projects (the csproj also Imports it directly, so the fonts land beside
    this assembly and flow on to the test projects that reference it by
    ProjectReference). It defines the _CodeBrixTkCanvasCollectPackageFonts
    target, which copies the .ttf/.ttf.manifest files out of the restored
    CodeBrix.Platform.Fonts.* packages into
    <app base>/CodeBrix.Platform.Fonts.<Name>/Fonts/ — the layout
    FontManager probes and the same layout a CodeBrix.Platform app's asset
    pipeline produces. Consumers opt out with
    <CodeBrixTkCanvasDisableFontCopy>true</CodeBrixTkCanvasDisableFontCopy>.
    Keep this file in step with the equivalent target in
    CodeBrix.PdfDocCreate.Html2Pdf. .TkCanvas.GraphicsCore packs the same
    file renamed after its own package id — NuGet imports it only under
    that name.
  * License metadata: ALL OF THEM declare plain BSD-2-Clause, matching their
    .BsdLicenseForever package ids. .TclTk additionally PREPENDS the upstream
    attribution to the family copyright line (the upstream license requires
    the original notice to travel with derivatives) and discloses the
    Eagle-derived, Tcl/Tk-licensed half through THIRD-PARTY-NOTICES.txt,
    which is packed. .Extras and .TkCanvas are entirely original code and
    carry the family copyright only.
    DO NOT declare "TCL AND BSD-2-Clause": nuget.org accepts an expression
    only when every SPDX identifier in it is OSI- or FSF-approved, and "TCL"
    is not, so the push is rejected with "Unsupported licenses: TCL". The
    alternative is a <PackageLicenseFile>; we chose the expression.
    PackageRequireLicenseAcceptance is on for all of them.
  * PackageProjectUrl / RepositoryUrl:
    https://github.com/ellisnet/CodeBrix.Platform.TclTk

PROVENANCE AND VENDORED SOURCES
===============================
  * CodeBrix.Platform.TclTk is a port (source derivative) of the Eagle
    project by Joe Mistachkin and the Eagle Development Team
    (https://github.com/mistachkin/eagle, https://eagle.to/), Tcl/Tk
    License. The port was a rebrand-in-place: every "Eagle.*" namespace
    became "CodeBrix.Platform.TclTk.*" (Eagle._Components.Public ->
    CodeBrix.Platform.TclTk._Components.Public, etc.), the base
    preprocessor symbol EAGLE became TCLTK, the script extension became
    ".tcltk" and the library directory "lib/TclTk1.0". Each ported file
    keeps a "//was previously: <upstream namespace>" comment on its
    namespace line; that comment and the copyright/license text are the
    ONLY places the word "Eagle" may appear (plus the
    BooleanResultMode.EagleCompat enum member, which names the inherited
    behavior). Never introduce "Eagle" into a new identifier.
  * The preprocessor symbol set was derived from the upstream known-good
    netstandard constant set, pruned of features that cannot compile on
    cross-platform .NET (System.Web, BinaryFormatter, WinForms, the
    Windows console and WinTrust paths, remoting/CAS, Mono legacy hacks)
    and tuned against the compiler. TCL_WRAPPER is deliberately NOT
    defined: it only switches TclApi / TclBridge / TclThread from internal
    to public, and the family does not expose those types.
  * The Extras command surfaces reproduce the observable behavior of
    tclsqlite ("sqlite3") and pdf4tcl 0.7 as original code; no tclsqlite
    or pdf4tcl source is present in src/.
  * TkCanvas reproduces the observable behavior of Tk 8.6 as original
    code; real Tk (wish 8.6.16) is the behavior ORACLE, not a source.
    Colors follow the Tk 8.6 "Web colors" list.
  * THIRD-PARTY-NOTICES.txt is the one-stop record of every third-party
    work whose source or assets are present in the repository (ported
    engine, vendored test fixtures, sample assets). Referenced NuGet
    packages are NOT covered there — their notices ship with them.
  * samples/DRAKON.Brix vendors DRAKON Editor (public domain) unmodified
    under src/DRAKON.Brix.Core/Assets/drakon with its own PROVENANCE.txt
    (exceptions: the Liberation Mono font under the GPLv2 font-embedding
    exception, and pdf4tcl's pkgIndex.tcl). See EXTRAS-README.txt.
  * Fidelity policy (family-wide): the engine and toolkit track stock
    Tcl/Tk behavior. Divergences that consumers can observe are closed
    with OPT-IN switches (BooleanResultMode.TclshCompat is the model;
    CacheParsedScripts and ProductionMode are opt-in for the same reason)
    so that existing consumers never change behavior silently. Known,
    accepted divergences are listed in the consumer AGENT-READMEs and
    must stay listed there.

CODING CONVENTIONS
==================
  * Target framework net10.0 only; no multi-targeting.
  * Nullable reference types are OFF in .TclTk, .Extras and .TkCanvas (no
    "#nullable enable", no "?" on reference types, no null-forgiveness
    "!").
  * No global usings; usings are explicit and at the top of each file. The
    one exception is the two GraphicsCoreTypeAliases.cs files.
  * Sanctioned deviations in the PORTED interpreter only (documented; do
    not imitate in new code): XML docs off + NoWarn 1591 and the
    obsolete-API families, upstream block-scoped namespaces, per-file
    "//was previously:" provenance comments, POSIX-named interop types
    (dlopen, rlimit, timespec, utsname, ...) kept verbatim for fidelity.
  * New code — everything in .Extras and .TkCanvas, and anything new
    added to the interpreter outside the ported files — has XML doc
    comments ON, no suppressions, file-scoped namespaces, and the
    CodeBrix .cs top-of-file layout.
  * Public .TclTk API additions (e.g. BooleanResultMode,
    CacheParsedScripts, ProductionMode) carry full XML summaries even
    though the project does not emit a documentation file.
  * Tests: <Class>Tests.cs naming, snake_case method names describing the
    behavior, //Arrange //Act //Assert comments, xUnit v3 +
    SilverAssertions. Every expected value that mirrors Tcl/Tk behavior
    is captured from the real oracle and says so in the test's summary.
  * Custom Tcl commands derive from CodeBrix.Platform.TclTk._Commands
    .Default, take an ICommandData in the constructor, override Execute,
    and are registered with AddCommand + ProvidePackage (TclTkExtras.cs
    is the reference implementation).
  * Never name the UI platform's upstream project in code, comments or
    docs; the UI platform is CodeBrix.Platform.
  * Consumer-facing documentation lives in the AGENT-README files;
    maintainer facts (this file) and sample/tool notes (EXTRAS-README.txt)
    must not leak back into them.

NOTES
=====
  * The interpreter's embedded script library is lib/TclTk1.0/*.tcltk
    (init.tcltk is the entry point; safe.tcltk, object.tcltk, shell.tcltk,
    embed.tcltk, ... are the upstream library files renamed). Changing a
    library file means rebuilding library.resx's ResXFileRef links.
  * The optional native Tcl bridge IS part of this build: TCL and the
    TCL_* symbols are defined and no bridge source is excluded, so
    TclApi / TclBridge / TclThread (internal, because TCL_WRAPPER is off)
    and the public ITclManager / ITclEntityManager surface on Interpreter
    (HasTcl, LoadTcl, UnloadTcl, GetTclPatchLevel, CreateTclInterpreter,
    EvaluateTclScript, ...) plus the [tcl] script command all ship. It is
    dormant — it does nothing until something loads a native Tcl library —
    and NO test in this repository covers it. Treat it as unverified
    surface: do not advertise it to consumers as supported, and do not
    "clean it out" without a decision, because the symbol set is what
    determines several conditional signatures (AddObject and ObjectData
    take an extra 'interpName' parameter under NATIVE && TCL).
  * Anything under samples/*/bin and obj is build output; grep the
    source trees (src/, Assets/) when looking for the "for DRAKON.Brix"
    change-note markers described in EXTRAS-README.txt.
================================================================================
