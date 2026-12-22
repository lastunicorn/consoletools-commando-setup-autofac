using Autofac;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Routing;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Autofac;

internal class CommandFactory : ICommandFactory
{
	private readonly IComponentContext context;

	public CommandFactory(IComponentContext context)
	{
		this.context = context ?? throw new ArgumentNullException(nameof(context));
	}

	public object Create(CommandMetadata commandMetadata)
	{
		switch (commandMetadata.CommandKind)
		{
			case CommandKind.None:
				throw new TypeIsNotCommandException(commandMetadata.Type);

			case CommandKind.WithoutResult:
			case CommandKind.WithResult:
				return context.Resolve(commandMetadata.Type);

			default:
				throw new ArgumentOutOfRangeException();
		}
	}

	public object CreateView(Type viewType)
	{
		return context.Resolve(viewType);
	}
}