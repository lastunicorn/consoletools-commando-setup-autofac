using System.Reflection;
using Autofac;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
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
	/// specified assemblies, using the default command line syntax, <see cref="CliSyntax"/>.
	/// </summary>
	public static void RegisterCommando(this ContainerBuilder containerBuilder, params Assembly[] assemblies)
	{
		RegisterCommando(containerBuilder, typeof(CliSyntax), assemblies);
	}

	/// <summary>
	/// Registers the Commando services, the built-in commands and the commands and views found in the
	/// specified assemblies, using the specified command line syntax, which must implement
	/// <see cref="ICliSyntax"/>.
	/// </summary>
	public static void RegisterCommando(this ContainerBuilder containerBuilder, Type commandParserType, params Assembly[] assemblies)
	{
		containerBuilder.RegisterType<EnhancedConsole>().AsSelf();

		containerBuilder.RegisterType<CommandRouter>().AsSelf();
		containerBuilder.RegisterType<CommandFactory>().As<ICommandFactory>();
		containerBuilder.RegisterType(commandParserType).As<ICliSyntax>();

		MetadataContext metadataContext = new();
		metadataContext.LoadFromAssemblyContaining<MetadataContext>();
		metadataContext.LoadFrom(assemblies);

		metadataContext.Freeze();

		containerBuilder.RegisterInstance(metadataContext).AsSelf().SingleInstance();

		foreach (Type type in metadataContext.Commands.GetCommandTypes())
			containerBuilder.RegisterType(type).AsSelf();

		foreach (Type type in metadataContext.Views.GetViewTypes())
			containerBuilder.RegisterType(type).AsSelf();

		containerBuilder.RegisterType<Application>().AsSelf().SingleInstance();
	}
}