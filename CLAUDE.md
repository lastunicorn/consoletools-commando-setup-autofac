# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

`ConsoleTools.Commando.Setup.Autofac` is a .NET library that configures a ConsoleTools.Commando application to use Autofac as its dependency injection container. It is published on nuget.org as `ConsoleTools.Commando.Setup.Autofac`, the package ID it had in the `ConsoleTools.Commando` repo. The assembly name and the root namespace keep the `DustInTheWind.` prefix.

The solution `ConsoleTools.Commando.Setup.Autofac.slnx` has four projects under `sources/`:

- `ConsoleTools.Commando.Setup.Autofac`: the library, the only project packed. Targets `net8.0`.
- `ConsoleTools.Commando.Setup.Autofac.Demo.Builder`: a console app that sets up the library with `ApplicationBuilder`. Targets `net10.0`.
- `ConsoleTools.Commando.Setup.Autofac.Demo.DependencyInjection`: a console app that sets up the library with `RegisterCommando` on a `ContainerBuilder`. Targets `net10.0`.
- `ConsoleTools.Commando.Setup.Autofac.Tests`: the tests (xunit v3).

## Commands

```bash
dotnet build ConsoleTools.Commando.Setup.Autofac.slnx -c Release
dotnet test ConsoleTools.Commando.Setup.Autofac.slnx -c Release --no-build
dotnet run --project sources/ConsoleTools.Commando.Setup.Autofac.Demo.Builder
dotnet run --project sources/ConsoleTools.Commando.Setup.Autofac.Demo.DependencyInjection
```

## Architecture

The library holds only what is specific to Autofac. The rest of the setup is in the core package, in the `DustInTheWind.ConsoleTools.Commando.Setup` namespace, the parent of the library's namespace, so it needs no `using`.

- `ApplicationBuilder` derives from `ApplicationBuilderBase<ApplicationBuilder>`, which holds the settings, like the metadata, the syntax, the console output and the handlers, and the container once it is built. It has the `RegisterCommandsFrom...` methods, the methods that set the settings, like `UseSyntax`, `UseConsoleOutput` or `HandleExceptions`, `Build`, `RunAsync` and `DisposeAsync`. The builder adds `Create()`, `ConfigureServices(Action<ContainerBuilder>)` and `BuildContainer`:
  - `ConfigureServices` records the action. It runs when the application is built.
  - `BuildContainer` registers the Commando services in a new `ContainerBuilder`, then runs the recorded actions, so that a service they register replaces the Commando one, builds the container and returns `new BuiltContainer(x => container.Resolve(x), container.DisposeAsync)`. The core disposes the container when the run of `RunAsync` ends, or when the builder is disposed after `Build`. It disposes the services that it created, the transients included.
- `ContainerBuilderExtensions.RegisterServices` (internal) translates each `ServiceRegistration` of the core into an Autofac registration: `RegisterInstance` with `ExternallyOwned()`, since Autofac disposes the instances it is given otherwise, and an instance belongs to whoever gave it, or `RegisterType` with `SingleInstance()` or `InstancePerDependency()`. A `Factory` goes through `RegistrationBuilder.ForDelegate(serviceType, ...)` and `RegisterComponent`, because `Register(...)` gives the limit type `object`, which Autofac refuses for the service type. The context received by the delegate is valid only during the call, so the factory resolves through `context.Resolve<IComponentContext>()`, which stays valid.
- `DependencyContainerSetup.RegisterCommando`, the legacy setup, registers `CommandoServices.CreateRegistrations(syntaxType, assemblies)` into the application's `ContainerBuilder`, with `PosixSyntax` by default.
- The core registers its own `ICommandFactory`, which creates the commands and the views through the container. The library has none.

A new builder setting goes in the core's base class, with no change here. Only a change to `ServiceRegistration` or to the `BuildContainer` contract needs one.

## Documentation

- [doc/code-conventions.md](doc/code-conventions.md): the C# conventions, imported at the end of this file.

## Changelog

`CHANGELOG.md` and `releasenotes.txt` are written for the users of the package: the changelog is packed into it, and the release notes are shown on nuget.org. Record only what they need to know.

A change that affects the users gets an entry under `## Unreleased` at the top of `CHANGELOG.md`, in the same commit as the change: a change to the public API or to its behavior, a fix of a bug in a released version, a change to the target frameworks, to the package dependencies or to the license. Any other change gets no entry: refactoring, non-public code, tests, the demos, build, CI, documentation, code style.

Describe what the users see, not how it was done: `- [bugfix] Loading a missing file returns NotFound instead of throwing.`, not `- [bugfix] Added a check in the file loader.`

The users see only the difference between two releases. A change to something already in the `Unreleased` section updates its entry instead of adding one: fixing a feature that was not released yet is not a `[bugfix]`, and removing it deletes its entry.

An entry is a list item that starts with its tag:

- `[new]`: a new feature
- `[change]`: changed behavior, target frameworks, dependencies or license
- `[bugfix]`: a fix of a bug in a released version
- `[delete]`: a removed feature

A long entry continues on the next lines, indented with 2 spaces.

Don't rename the `Unreleased` section or edit `releasenotes.txt`: the `dotnet-lib-release` skill does both at release time.

@doc/code-conventions.md
