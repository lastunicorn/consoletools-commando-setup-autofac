namespace DustInTheWind.ConsoleTools.Commando.Setup.Autofac.Demo.Builder.Commands.Default;

internal class DefaultView : ViewBase<DefaultViewModel>
{
	public override void Display(DefaultViewModel viewModel)
	{
		WriteTitle("Default command");
		WriteValue("Text", viewModel.Text);
	}
}