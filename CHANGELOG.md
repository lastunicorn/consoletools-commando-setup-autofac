# ConsoleTools.Commando.Setup.Autofac

## Unreleased

## v3.0.1

- [change] References ConsoleTools.Commando 3.0.1.
- [change] The package has a new icon, the one of ConsoleTools.Commando: a C around a gold prompt
  chevron, on olive.

## v3.0.0-beta

- [change] References ConsoleTools.Commando 3.0.0-alpha.5.
- [change] ApplicationBuilder derives from ApplicationBuilderBase<ApplicationBuilder>, in the core
  package. Its methods are the same, except UseCommandParser, which is removed: the code that calls
  them compiles unchanged, but it must be recompiled.
- [new] UseSyntax(ICliSyntax), UseSyntax<TSyntax>() and UseSyntax(Type) choose the syntax, like
  `UseSyntax(new WindowsSyntax())`. UseSyntax(Type) takes a type known only at run time, like one
  read from the configuration.
- [delete] UseCommandParser(Type) is removed. UseSyntax(Type) replaces it:
  `UseSyntax(typeof(WindowsSyntax))`.
- [change] The syntax is created once, with ApplicationBuilder and with RegisterCommando: the
  application and the help command share it. It was created for each service that needed it.
- [new] HandleUsageErrors sets the handler of the Application.UsageError event.
- [new] UseConsoleOutput chooses the output of the application, UseParsingCulture the culture in
  which the values of the command line are read, the invariant one by default, AddValueConverter
  converts the values of a type, and HandleUnknownArguments chooses what to do with the arguments
  that no parameter uses. RegisterCommandsFromAssemblyContaining<T>() registers the commands of the
  assembly that contains T.
- [new] RunAsync builds the application, runs it and disposes the container:
  `return await ApplicationBuilder.Create().RegisterCommandsFrom(...).RunAsync(args);`. Disposing
  the container disposes the services that it created, like files or connections, but not the
  instances given to UseSyntax or UseConsoleOutput. A failure while building the application, or
  while disposing the container, reaches the HandleExceptions handler and exits with code 1, or
  keeps the exit code of the run when it is not 0.
- [new] ApplicationBuilder is IAsyncDisposable. After Build(), dispose it once the application has
  run, to dispose the container: `await using ApplicationBuilder builder = ...`. Before, nothing
  disposed it.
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
