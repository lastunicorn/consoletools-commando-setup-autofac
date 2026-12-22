using System.Reflection;
using Autofac;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Autofac.Demo.DependencyInjection;

internal class Setup
{
	public static IContainer ConfigureServices()
	{
		ContainerBuilder containerBuilder = new();

		Assembly presentationAssembly = Assembly.GetExecutingAssembly();
		containerBuilder.RegisterCommando(presentationAssembly);

		return containerBuilder.Build();
	}
}