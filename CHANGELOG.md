# ConsoleTools.Commando.Setup.Autofac

## Unreleased

- [change] References ConsoleTools.Commando 3.0.0-alpha.4.
- [change] ApplicationBuilder derives from ApplicationBuilderBase<ApplicationBuilder>, in the core
  package. Its methods are the same, so the code that calls them compiles unchanged, but it must be
  recompiled.
- [new] UseSyntax(ICliSyntax) and UseSyntax<TSyntax>() choose the syntax, like
  `UseSyntax(new WindowsSyntax())`. UseCommandParser(Type) is obsolete.
- [change] The syntax is created once, with ApplicationBuilder and with RegisterCommando: the
  application and the help command share it. It was created for each service that needed it.
- [new] HandleUsageErrors sets the handler of the Application.UsageError event.
- [new] RunAsync builds the application and runs it:
  `return await ApplicationBuilder.Create().RegisterCommandsFrom(...).RunAsync(args);`. A failure
  while building it reaches the HandleExceptions handler and exits with code 1.
- [change] ConfigureServices runs its action when the application is built, after the Commando
  services are registered, instead of at once. A service that it registers, like an ICliSyntax,
  replaces the Commando one.
- [change] RegisterCommando with a syntax type throws ArgumentException at once when the type is not
  a syntax, instead of when the container is built.

## v3.0.0-alpha.3

- [change] References ConsoleTools.Commando 3.0.0-alpha.3, and no longer ConsoleTools.Commando.Parsing.
  The default syntax is PosixSyntax, from the DustInTheWind.ConsoleTools.Commando.Syntax namespace,
  instead of the obsolete CliSyntax, which was the same syntax. An application that names CliSyntax
  itself uses PosixSyntax instead, or references ConsoleTools.Commando.Parsing.
- [change] An application that passes typeof(WindowsSyntax) to UseCommandParser or RegisterCommando
  imports DustInTheWind.ConsoleTools.Commando.Syntax instead of DustInTheWind.ConsoleTools.Commando.Parsing.

## v3.0.0-alpha.2

- [none] Moved from the ConsoleTools.Commando repository, with its two demos. It references
  ConsoleTools.Commando 3.0.0-alpha as NuGet packages and keeps the package ID
  ConsoleTools.Commando.Setup.Autofac.
- [change] Targets .NET 8.0 instead of .NET 6.0.
- [change] Licensed under MIT instead of GPL v3. The source files no longer carry the GPL header.
- [none] The publish workflow accepts prerelease tags, like v3.0.0-alpha.1.
- [none] Reformatted the C# files with tabs.
- [none] Added the package icon and a .gitattributes file.
- [none] Documented the public types, fixed the README sample to use IConsoleCommand, and renamed the
  Demo namespaces to match their folders.
- [none] All text files use LF line endings on every OS, instead of CRLF for the C# files.
