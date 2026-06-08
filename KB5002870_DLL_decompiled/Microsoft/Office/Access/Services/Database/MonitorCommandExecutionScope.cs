using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal sealed class MonitorCommandExecutionScope : IDisposable
{
	private SecureSqlCommand m_command;

	public MonitorCommandExecutionScope(SecureSqlCommand command)
	{
		m_command = command;
		m_command.PreExecuteCommandActions();
	}

	public void Dispose()
	{
		m_command.PostExecuteCommandActions();
		ULS.SendTraceTag(2138447u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Command took {0} milliseconds to execute.", m_command.CommandExecutionTimeInMilliseconds);
		if (RequestCache.CachedRequestMetrics != null)
		{
			RequestCache.CachedRequestMetrics.AddSqlRequestDuration(m_command.CommandExecutionTimeInMilliseconds);
		}
	}
}
