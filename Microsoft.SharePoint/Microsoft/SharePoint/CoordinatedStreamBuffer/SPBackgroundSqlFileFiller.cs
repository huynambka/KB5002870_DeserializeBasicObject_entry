using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A87 RID: 6791
	internal abstract class SPBackgroundSqlFileFiller : SPBackgroundFileFiller
	{
		// Token: 0x06010F9F RID: 69535 RVA: 0x00692FBC File Offset: 0x006911BC
		internal SPBackgroundSqlFileFiller(string scopeName, SPMonitoredScope parentScope, SPBackgroundFillerManager fillerMgr, SPDiagnosticsState diagState, int pageSize, SqlSession session, SPCoordinatedStreamBuffer csb)
			: base(scopeName, parentScope, fillerMgr, diagState, pageSize, csb)
		{
			this.m_session = new AsyncSqlSession(session, null);
			this.m_callback = new AsyncCallback(this.OnReadComplete);
		}

		// Token: 0x06010FA0 RID: 69536 RVA: 0x00692FF0 File Offset: 0x006911F0
		private void OnReadComplete(IAsyncResult result)
		{
			using (base.SetDiagnosticsInThread())
			{
				AsyncSqlSession.AsyncReaderRequest asyncReaderRequest = result as AsyncSqlSession.AsyncReaderRequest;
				try
				{
					SPInterval spinterval = (SPInterval)result.AsyncState;
					using (SqlDataReader sqlDataReader = this.m_session.EndExecuteReader(result))
					{
						if (!sqlDataReader.Read())
						{
							ULS.SendTraceTag(846756456U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Detected an attempt to read a file which has been updated or removed.");
							throw new InvalidOperationException(SPConstants.BlobConcurrencyExceptionMessage);
						}
						long num = base.StreamBuffer.FillAtOffsetFromDataReader(spinterval.OffsetLeft, sqlDataReader, 0);
						if (num != spinterval.Count)
						{
							ULS.SendTraceTag(1668117553U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "We expected to read {0} bytes from the database,but it seems that we only read {1}.", new object[] { spinterval.Count, num });
							throw new InvalidOperationException("Incomplete Read from Datasource");
						}
						while (sqlDataReader.NextResult())
						{
						}
					}
					if (asyncReaderRequest.Command.ReturnValue != 0)
					{
						ULS.SendTraceTag(880441648U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Unexpected failure reading from SQL. {0}", new object[] { asyncReaderRequest.Command.ReturnValue });
						throw new InvalidOperationException("SQL Exception occurred on Read");
					}
					base.DoNextOperation();
				}
				catch (Exception ex)
				{
					base.RecordException(ex);
				}
				finally
				{
					asyncReaderRequest.Dispose();
				}
			}
		}

		// Token: 0x06010FA1 RID: 69537 RVA: 0x006931A0 File Offset: 0x006913A0
		protected override void StartNextFill(SPInterval iNext)
		{
			using (base.SetDiagnosticsInThread())
			{
				SPSqlCommand command = this.GetCommand(iNext);
				CommandBehavior commandBehavior = CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection;
				if (!DeveloperDashboard.IsEnabled && !SPSqlIoMonitor.Enabled)
				{
					commandBehavior |= CommandBehavior.SingleResult | CommandBehavior.SingleRow;
				}
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
				{
					this.m_session.BeginExecuteReader(iNext, this.m_callback, command, commandBehavior, base.DiagnosticsState, base.ForegroundScope);
				}
			}
		}

		// Token: 0x06010FA2 RID: 69538
		protected abstract SPSqlCommand GetCommand(SPInterval iNext);

		// Token: 0x0400AE31 RID: 44593
		private AsyncSqlSession m_session;

		// Token: 0x0400AE32 RID: 44594
		private AsyncCallback m_callback;
	}
}
