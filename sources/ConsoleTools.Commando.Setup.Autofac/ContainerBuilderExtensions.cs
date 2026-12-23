using Autofac;
using Autofac.Builder;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Autofac;

internal static class ContainerBuilderExtensions
{
	/// <summary>
	/// Registers the Commando services in the Autofac container.
	/// </summary>
	public static void RegisterServices(this ContainerBuilder containerBuilder, IEnumerable<ServiceRegistration> registrations)
	{
		foreach (ServiceRegistration registration in registrations)
			RegisterService(containerBuilder, registration);
	}

	/// <summary>
	/// An instance belongs to whoever gave it, like the console output given to
	/// <see cref="ApplicationBuilderBase{TBuilder}.UseConsoleOutput"/>, so the container does not dispose it.
	/// </summary>
	private static void RegisterService(ContainerBuilder containerBuilder, ServiceRegistration registration)
	{
		if (registration.Instance != null)
		{
			containerBuilder.RegisterInstance(registration.Instance)
				.As(registration.ServiceType)
				.ExternallyOwned();
		}
		else if (registration.Factory != null)
		{
			IRegistrationBuilder<object, SimpleActivatorData, SingleRegistrationStyle> registrationBuilder = RegistrationBuilder
				.ForDelegate(registration.ServiceType, (context, _) => CreateFromFactory(context, registration))
				.As(registration.ServiceType);

			SetLifetime(registrationBuilder, registration.Lifetime);
			containerBuilder.RegisterComponent(registrationBuilder.CreateRegistration());
		}
		else
		{
			IRegistrationBuilder<object, ConcreteReflectionActivatorData, SingleRegistrationStyle> registrationBuilder = containerBuilder
				.RegisterType(registration.ImplementationType)
				.As(registration.ServiceType);

			SetLifetime(registrationBuilder, registration.Lifetime);
		}
	}

	/// <summary>
	/// The context received by a delegate is valid only during the call, so the factory receives the
	/// component context resolved from it, which stays valid.
	/// </summary>
	private static object CreateFromFactory(IComponentContext context, ServiceRegistration registration)
	{
		IComponentContext componentContext = context.Resolve<IComponentContext>();
		return registration.Factory(x => componentContext.Resolve(x));
	}

	private static void SetLifetime<TLimit, TActivatorData, TRegistrationStyle>(IRegistrationBuilder<TLimit, TActivatorData, TRegistrationStyle> registrationBuilder, RegistrationLifetime lifetime)
	{
		if (lifetime == RegistrationLifetime.Singleton)
			registrationBuilder.SingleInstance();
		else
			registrationBuilder.InstancePerDependency();
	}
}