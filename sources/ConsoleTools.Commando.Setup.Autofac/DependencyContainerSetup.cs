using System.Reflection;
using Autofac;
using DustInTheWind.ConsoleTools.Commando.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Autofac;

/// <summary>
/// Registers Commando into an existing Autofac <see cref="ContainerBuilder"/>.
/// The recommended setup is the one using <see cref="ApplicationBuilder"/>.
/// </summary>
public static class DependencyContainerSetup
{
	/// <summary>
	/// Registers the Commando services, the built-in commands and the commands and views found in the
	/// specified assemblies, using the default command line syntax, <see cref="PosixSyntax"/>.
	/// </summary>
	public static void RegisterCommando(this ContainerBuilder containerBuilder, params Assembly[] assemblies)
	{
		RegisterCommando(containerBuilder, typeof(PosixSyntax), assemblies);
	}

	/// <summary>
	/// Registers the Commando services, the built-in commands and the commands and views found in the
	/// specified assemblies, using the specified command line syntax, which must implement
	/// <see cref="ICliSyntax"/>.
	/// </summary>
	public static void RegisterCommando(this ContainerBuilder containerBuilder, Type commandParserType, params Assembly[] assemblies)
	{
		IReadOnlyList<ServiceRegistration> registrations = CommandoServices.CreateRegistrations(commandParserType, assemblies);
		containerBuilder.RegisterServices(registrations);
	}
}