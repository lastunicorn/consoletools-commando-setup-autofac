using Autofac;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Autofac.Demo.DependencyInjection;

/// <summary>
/// Note: The suggested setup approach is the one using <see cref="ApplicationBuilder"/>.
/// </summary>
internal static class Program
{
	private static async Task Main(string[] args)
	{
		IContainer container = Setup.ConfigureServices();

		await using ILifetimeScope lifetimeScope = container.BeginLifetimeScope();

		Application application = lifetimeScope.Resolve<Application>();
		await application.RunAsync(args);
	}
}