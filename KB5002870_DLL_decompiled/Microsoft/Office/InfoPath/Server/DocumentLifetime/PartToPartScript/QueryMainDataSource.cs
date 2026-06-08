using System;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime.PartToPartScript;

internal sealed class QueryMainDataSource : IPartToPartScriptEntry
{
	internal QueryMainDataSource()
	{
	}

	public void Execute(Document document)
	{
		if (!TryExecute(document, out var exception))
		{
			throw exception;
		}
	}

	public bool TryExecute(Document document, out Exception exception)
	{
		Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter mainQueryAdapter = document.Solution.DataAdapters.MainQueryAdapter;
		exception = null;
		if (mainQueryAdapter != null)
		{
			string name = mainQueryAdapter.Name;
			try
			{
				document.DataAdapters[name].Execute();
			}
			catch (Exception ex)
			{
				if (UserMessages.IsFatalException(ex))
				{
					throw;
				}
				exception = ex;
			}
		}
		else
		{
			exception = new InvalidOperationException();
		}
		return exception == null;
	}
}
