using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal abstract class SPBackgroundSqlFileFiller : SPBackgroundFileFiller
{
	private AsyncSqlSession m_session;

	private AsyncCallback m_callback;

	internal SPBackgroundSqlFileFiller(string scopeName, SPMonitoredScope parentScope, SPBackgroundFillerManager fillerMgr, SPDiagnosticsState diagState, int pageSize, SqlSession session, SPCoordinatedStreamBuffer csb)
		: base(scopeName, parentScope, fillerMgr, diagState, pageSize, csb)
	{
		m_session = new AsyncSqlSession(session);
		m_callback = OnReadComplete;
	}

	private void OnReadComplete(IAsyncResult result)
	{
		using (SetDiagnosticsInThread())
		{
			AsyncSqlSession.AsyncReaderRequest asyncReaderRequest = result as AsyncSqlSession.AsyncReaderRequest;
			try
			{
				SPInterval sPInterval = (SPInterval)result.AsyncState;
				using (SqlDataReader sqlDataReader = m_session.EndExecuteReader(result))
				{
					if (!sqlDataReader.Read())
					{
						ULS.SendTraceTag(846756456u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Detected an attempt to read a file which has been updated or removed.");
						throw new InvalidOperationException(SPConstants.BlobConcurrencyExceptionMessage);
					}
					long num = base.StreamBuffer.FillAtOffsetFromDataReader(sPInterval.OffsetLeft, sqlDataReader, 0);
					if (num != sPInterval.Count)
					{
						ULS.SendTraceTag(1668117553u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We expected to read {0} bytes from the database,but it seems that we only read {1}.", sPInterval.Count, num);
						throw new InvalidOperationException("Incomplete Read from Datasource");
					}
					while (sqlDataReader.NextResult())
					{
					}
				}
				if (asyncReaderRequest.Command.ReturnValue != 0)
				{
					ULS.SendTraceTag(880441648u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Unexpected failure reading from SQL. {0}", asyncReaderRequest.Command.ReturnValue);
					throw new InvalidOperationException("SQL Exception occurred on Read");
				}
				DoNextOperation();
			}
			catch (Exception e)
			{
				RecordException(e);
			}
			finally
			{
				asyncReaderRequest.Dispose();
			}
		}
	}

	protected override void StartNextFill(SPInterval iNext)
	{
		using (SetDiagnosticsInThread())
		{
			SPSqlCommand command = GetCommand(iNext);
			CommandBehavior commandBehavior = CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection;
			if (!DeveloperDashboard.IsEnabled && !SPSqlIoMonitor.Enabled)
			{
				commandBehavior |= CommandBehavior.SingleResult | CommandBehavior.SingleRow;
			}
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
			{
				m_session.BeginExecuteReader(iNext, m_callback, command, commandBehavior, base.DiagnosticsState, base.ForegroundScope);
			}
		}
	}

	protected abstract SPSqlCommand GetCommand(SPInterval iNext);
}
