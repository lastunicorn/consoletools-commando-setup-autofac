namespace DustInTheWind.ConsoleTools.Commando.Setup.Autofac.Demo.DependencyInjection.Commands.Default;

[AnonymousCommand(Description = "Default command to be executed when no command name is specified.")]
internal class DefaultCommand : IConsoleCommand<DefaultViewModel>
{
	[NamedParameter("text", ShortName = 't')]
	public string Text { get; set; }

	public Task<DefaultViewModel> Execute()
	{
		DefaultViewModel viewModel = new()
		{
			Text = Text
		};

		return Task.FromResult(viewModel);
	}
}