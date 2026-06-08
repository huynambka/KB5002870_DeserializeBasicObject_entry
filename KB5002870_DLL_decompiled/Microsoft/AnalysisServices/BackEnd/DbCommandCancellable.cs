using System.Data;

namespace Microsoft.AnalysisServices.BackEnd;

internal class DbCommandCancellable : ICancellable
{
	private IDbCommand command;

	internal DbCommandCancellable(IDbCommand command)
	{
		this.command = command;
	}

	public void Cancel()
	{
		if (command != null)
		{
			command.Cancel();
		}
	}
}
