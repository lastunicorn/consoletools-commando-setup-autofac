using Autofac;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Autofac;

/// <summary>
/// Builds a Commando <see cref="Application"/> whose commands, views and services are created by
/// the Autofac dependency injection container.
/// </summary>
public class ApplicationBuilder : ApplicationBuilderBase<ApplicationBuilder>
{
	private readonly List<Action<ContainerBuilder>> configureServicesActions = [];

	private ApplicationBuilder()
	{
	}

	/// <summary>
	/// Creates a new <see cref="ApplicationBuilder"/>, with the built-in commands, like help, already
	/// registered.
	/// </summary>
	public static ApplicationBuilder Create()
	{
		return new ApplicationBuilder();
	}

	/// <summary>
	/// Registers more services in the Autofac <see cref="ContainerBuilder"/>, like the ones the commands
	/// depend on. The action runs when the application is built, after the Commando services are
	/// registered, so a service that it registers replaces the Commando one.
	/// </summary>
	public ApplicationBuilder ConfigureServices(Action<ContainerBuilder> action)
	{
		if (action == null)
			throw new ArgumentNullException(nameof(action));

		configureServicesActions.Add(action);

		return this;
	}

	/// <summary>
	/// Registers the services in a new Autofac container, then runs the actions given to
	/// <see cref="ConfigureServices"/>, and builds the container.
	/// </summary>
	protected override Func<Type, object> BuildContainer(IReadOnlyList<ServiceRegistration> registrations)
	{
		ContainerBuilder containerBuilder = new();
		containerBuilder.RegisterServices(registrations);

		foreach (Action<ContainerBuilder> action in configureServicesActions)
			action(containerBuilder);

		IContainer container = containerBuilder.Build();
		return x => container.Resolve(x);
	}
}