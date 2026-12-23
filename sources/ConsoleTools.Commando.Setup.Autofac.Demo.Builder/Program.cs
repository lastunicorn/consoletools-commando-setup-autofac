using DustInTheWind.ConsoleTools.Commando.Setup.Autofac.Demo.Builder.Commands.Dummy;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Autofac.Demo.Builder;

internal static class Program
{
	public static async Task<int> Main(string[] args)
	{
		return await ApplicationBuilder.Create()
			.RegisterCommandsFromAssemblyContaining(typeof(DummyCommand))
			.HandleExceptions(HandleUnhandledApplicationException)
			.RunAsync(args);
	}

	/// <summary>
	/// Optional.
	/// If this method is provided, it allows the consumer to take specific actions when an
	/// unhandled exception is thrown during the execution.
	/// </summary>
	private static void HandleUnhandledApplicationException(object sender, UnhandledApplicationExceptionEventArgs e)
	{
#if DEBUG
		CustomConsole.WriteLineError(e.Exception);
#else
		CustomConsole.WriteLineError(e.Exception.Message);
#endif

		e.IsHandled = true;
	}
}