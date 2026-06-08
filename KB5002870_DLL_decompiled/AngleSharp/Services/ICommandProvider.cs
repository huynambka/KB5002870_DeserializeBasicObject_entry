using AngleSharp.Commands;

namespace AngleSharp.Services;

public interface ICommandProvider
{
	ICommand GetCommand(string name);
}
