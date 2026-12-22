namespace DustInTheWind.ConsoleTools.Commando.Setup.Autofac.Demo.Builder.Commands.ReadFile;

internal class ReadFileView : ViewBase<ReadFileViewModel>
{
	public override void Display(ReadFileViewModel viewModel)
	{
		WriteTitle("Reading a text file");
		WriteValue("File", viewModel.FilePath);
		WriteValueBelowName("Content", viewModel.Content);
	}
}