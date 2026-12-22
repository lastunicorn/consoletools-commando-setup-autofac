using System.Text;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Autofac.Demo.DependencyInjection.Commands.ReadFile;

[NamedCommand("read", Description = "Display the content of a text file.")]
internal class ReadFileCommand : IConsoleCommand<ReadFileViewModel>
{
	[AnonymousParameter(Order = 1, DisplayName = "file path", Description = "The path to the file that should be displayed.")]
	public string FilePath { get; set; }

	[NamedParameter("encoding", ShortName = 'e', IsMandatory = false, Description = "The text encoding to be used when reading the file.")]
	public Encoding Encoding { get; set; }

	public Task<ReadFileViewModel> Execute()
	{
		string content = Encoding == null
			? File.ReadAllText(FilePath)
			: File.ReadAllText(FilePath, Encoding);

		ReadFileViewModel viewModel = new()
		{
			FilePath = FilePath,
			Content = content
		};

		return Task.FromResult(viewModel);
	}
}