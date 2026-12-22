namespace DustInTheWind.ConsoleTools.Commando.Setup.Autofac.Demo.DependencyInjection.Commands.Dummy;

internal class DummyView : ViewBase<DummyViewModel>
{
	public override void Display(DummyViewModel viewModel)
	{
		WithIndentation("The result of the command execution:", () =>
		{
			WriteValue("Text", viewModel.Text);
			WriteValue("Flag", viewModel.Flag);
			WriteValue("Integer Number", viewModel.IntegerNumber);
			WriteValue("Real Number", viewModel.RealNumber);
			WriteValue("Character", viewModel.Character);
			WriteValue("Param 1", viewModel.Param1);
			WriteValue("Param 2", viewModel.Param2);
		});
	}
}