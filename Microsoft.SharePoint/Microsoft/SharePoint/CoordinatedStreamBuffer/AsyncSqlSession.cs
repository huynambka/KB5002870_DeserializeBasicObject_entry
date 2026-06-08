using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A84 RID: 6788
	internal class AsyncSqlSession : SqlSession
	{
		// Token: 0x06010F81 RID: 69505 RVA: 0x006928CD File Offset: 0x00690ACD
		internal AsyncSqlSession(SqlSession sessionInner, TaskCompletionSource<int> taskCompletionSource = null)
			: base(sessionInner)
		{
			base.AsynchronousProcessing = true;
			this._taskCompletionSource = taskCompletionSource;
		}

		// Token: 0x06010F82 RID: 69506 RVA: 0x006928E4 File Offset: 0x00690AE4
		internal IAsyncResult BeginExecuteReader(object state, AsyncCallback callback, SPSqlCommand command, CommandBehavior behavior, SPDiagnosticsState diagState, SPMonitoredScope parentScope)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			AsyncSqlSession.AsyncReaderRequest asyncReaderRequest = null;
			SqlConnection sqlConnection = null;
			this.OnExecuteReader(ref behavior);
			try
			{
				sqlConnection = this.OpenConnection();
				this.OnPreExecuteCommand(command);
				command.Connection = sqlConnection;
				asyncReaderRequest = new AsyncSqlSession.AsyncReaderRequest(state, sqlConnection, command, callback, diagState, parentScope);
				AsyncCallback asyncCallback = new AsyncCallback(this.OnExecuteAsyncReader);
				IAsyncResult asyncResult = command.BeginExecuteReader(asyncCallback, asyncReaderRequest, behavior);
				asyncReaderRequest.SetReady(asyncResult);
			}
			catch (Exception ex)
			{
				try
				{
					if (this._taskCompletionSource != null && !AsyncSqlSession.BlobReaderAsyncExceptionSettingKillSwitchIsActivated.Value)
					{
						this._taskCompletionSource.SetException(ex);
					}
					this.LogException(ex, command);
				}
				finally
				{
					command.Connection = null;
					this.CloseConnection(sqlConnection);
				}
				throw;
			}
			return asyncReaderRequest;
		}

		// Token: 0x06010F83 RID: 69507 RVA: 0x006929C4 File Offset: 0x00690BC4
		protected override void OnExecuteReader(ref CommandBehavior behavior)
		{
			base.OnExecuteReader(ref behavior);
		}

		// Token: 0x06010F84 RID: 69508 RVA: 0x006929CD File Offset: 0x00690BCD
		protected override void OnPreExecuteCommand(SqlCommand command)
		{
			base.OnPreExecuteCommand(command);
		}

		// Token: 0x06010F85 RID: 69509 RVA: 0x006929D8 File Offset: 0x00690BD8
		private void OnExecuteAsyncReader(IAsyncResult ar)
		{
			try
			{
				AsyncSqlSession.AsyncReaderRequest asyncReaderRequest = (AsyncSqlSession.AsyncReaderRequest)ar.AsyncState;
				if (asyncReaderRequest != null)
				{
					using (SPAggregateResourceTally.EstablishExisting(asyncReaderRequest.AggregateResourceTally))
					{
						try
						{
							SPThreadContext.Set<SqlQueryData>(asyncReaderRequest.SqlMonitoringData);
							asyncReaderRequest.MakeCallback();
						}
						finally
						{
							if (asyncReaderRequest.Command != null)
							{
								asyncReaderRequest.Command.Dispose();
								asyncReaderRequest.Command = null;
							}
							SPThreadContext.Set<SqlQueryData>(null);
						}
					}
					this.CloseConnection(asyncReaderRequest.Connection);
				}
			}
			catch (Exception ex)
			{
				try
				{
					ULS.SendTraceTag(1731227759U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "OnExecuteAsyncReader caught an unexpected exception {0}", new object[] { ex.ToString() });
					if (this._taskCompletionSource != null && !AsyncSqlSession.BlobReaderAsyncExceptionSettingKillSwitchIsActivated.Value)
					{
						this._taskCompletionSource.SetException(ex);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06010F86 RID: 69510 RVA: 0x00692AD4 File Offset: 0x00690CD4
		internal SqlDataReader EndExecuteReader(IAsyncResult ar)
		{
			SqlDataReader sqlDataReader2;
			try
			{
				SqlDataReader sqlDataReader = null;
				AsyncSqlSession.AsyncReaderRequest asyncReaderRequest = ar as AsyncSqlSession.AsyncReaderRequest;
				if (asyncReaderRequest != null)
				{
					SqlCommand sqlCommand = asyncReaderRequest.Command;
					IAsyncResult innerResult = asyncReaderRequest.InnerResult;
					using (innerResult.AsyncWaitHandle)
					{
						sqlDataReader = sqlCommand.EndExecuteReader(innerResult);
					}
					base.OnPostExecuteCommand(sqlCommand, asyncReaderRequest.SqlMonitoringData);
				}
				sqlDataReader2 = sqlDataReader;
			}
			catch (Exception ex)
			{
				if (this._taskCompletionSource != null && !AsyncSqlSession.BlobReaderAsyncExceptionSettingKillSwitchIsActivated.Value)
				{
					this._taskCompletionSource.SetException(ex);
				}
				throw;
			}
			return sqlDataReader2;
		}

		// Token: 0x0400AE20 RID: 44576
		private readonly TaskCompletionSource<int> _taskCompletionSource;

		// Token: 0x0400AE21 RID: 44577
		private static readonly Guid BlobReaderAsyncExceptionSettingKillSwitch = new Guid("51018847-a0e2-4d6c-9668-acf0ceaa681c");

		// Token: 0x0400AE22 RID: 44578
		internal static readonly LazyEvaluatedProperty<bool> BlobReaderAsyncExceptionSettingKillSwitchIsActivated = new LazyEvaluatedProperty<bool>(() => SPKillSwitch.IsActivated(AsyncSqlSession.BlobReaderAsyncExceptionSettingKillSwitch, "2/8/2018", "SNAP_BlobReaderAsyncExceptionSettingKillSwitch"), TimeSpan.FromSeconds(30.0));

		// Token: 0x02001A85 RID: 6789
		public class AsyncReaderRequest : IAsyncResult, IDisposable
		{
			// Token: 0x06010F89 RID: 69513 RVA: 0x00692BE0 File Offset: 0x00690DE0
			internal AsyncReaderRequest(object state, SqlConnection connection, SPSqlCommand command, AsyncCallback callback, SPDiagnosticsState diagState, SPMonitoredScope parentScope)
			{
				this.m_diagCtx = new SPAsyncThreadDiagnosticsContext(diagState);
				this.m_state = state;
				this.m_connection = connection;
				this.m_command = command;
				this.m_callback = callback;
				this.m_mre = new ManualResetEvent(false);
				this.SqlMonitoringData = new SqlQueryData(parentScope);
				this.AggregateResourceTally = SPAggregateResourceTally.Current;
			}

			// Token: 0x06010F8A RID: 69514 RVA: 0x00692C44 File Offset: 0x00690E44
			public virtual void Dispose()
			{
				if (this.m_mre != null)
				{
					this.m_mre.Close();
					this.m_mre = null;
				}
				this.SqlMonitoringData.Dispose();
				if (this.m_diagCtx != null)
				{
					this.m_diagCtx.Dispose();
					this.m_diagCtx = null;
				}
			}

			// Token: 0x06010F8B RID: 69515 RVA: 0x00692C90 File Offset: 0x00690E90
			internal void SetReady(IAsyncResult ar)
			{
				if (this.m_mre == null)
				{
					throw new ObjectDisposedException(base.GetType().ToString());
				}
				this.m_innerResult = ar;
				this.m_mre.Set();
			}

			// Token: 0x170053A1 RID: 21409
			// (get) Token: 0x06010F8C RID: 69516 RVA: 0x00692CBE File Offset: 0x00690EBE
			internal IAsyncResult InnerResult
			{
				get
				{
					if (this.m_mre == null)
					{
						throw new ObjectDisposedException(base.GetType().ToString());
					}
					this.m_mre.WaitOne();
					return this.m_innerResult;
				}
			}

			// Token: 0x170053A2 RID: 21410
			// (get) Token: 0x06010F8D RID: 69517 RVA: 0x00692CEB File Offset: 0x00690EEB
			internal SqlConnection Connection
			{
				get
				{
					return this.m_connection;
				}
			}

			// Token: 0x170053A3 RID: 21411
			// (get) Token: 0x06010F8E RID: 69518 RVA: 0x00692CF3 File Offset: 0x00690EF3
			// (set) Token: 0x06010F8F RID: 69519 RVA: 0x00692CFB File Offset: 0x00690EFB
			internal SPSqlCommand Command
			{
				get
				{
					return this.m_command;
				}
				set
				{
					this.m_command = value;
				}
			}

			// Token: 0x170053A4 RID: 21412
			// (get) Token: 0x06010F90 RID: 69520 RVA: 0x00692D04 File Offset: 0x00690F04
			// (set) Token: 0x06010F91 RID: 69521 RVA: 0x00692D0C File Offset: 0x00690F0C
			internal SqlQueryData SqlMonitoringData { get; private set; }

			// Token: 0x170053A5 RID: 21413
			// (get) Token: 0x06010F92 RID: 69522 RVA: 0x00692D15 File Offset: 0x00690F15
			// (set) Token: 0x06010F93 RID: 69523 RVA: 0x00692D1D File Offset: 0x00690F1D
			internal SPAggregateResourceTally AggregateResourceTally { get; private set; }

			// Token: 0x06010F94 RID: 69524 RVA: 0x00692D26 File Offset: 0x00690F26
			internal void MakeCallback()
			{
				this.m_callback(this);
			}

			// Token: 0x170053A6 RID: 21414
			// (get) Token: 0x06010F95 RID: 69525 RVA: 0x00692D34 File Offset: 0x00690F34
			public virtual object AsyncState
			{
				get
				{
					return this.m_state;
				}
			}

			// Token: 0x170053A7 RID: 21415
			// (get) Token: 0x06010F96 RID: 69526 RVA: 0x00692D3C File Offset: 0x00690F3C
			public virtual WaitHandle AsyncWaitHandle
			{
				get
				{
					return this.InnerResult.AsyncWaitHandle;
				}
			}

			// Token: 0x170053A8 RID: 21416
			// (get) Token: 0x06010F97 RID: 69527 RVA: 0x00692D49 File Offset: 0x00690F49
			public virtual bool CompletedSynchronously
			{
				get
				{
					return this.InnerResult.CompletedSynchronously;
				}
			}

			// Token: 0x170053A9 RID: 21417
			// (get) Token: 0x06010F98 RID: 69528 RVA: 0x00692D56 File Offset: 0x00690F56
			public virtual bool IsCompleted
			{
				get
				{
					return this.InnerResult.IsCompleted;
				}
			}

			// Token: 0x0400AE24 RID: 44580
			private object m_state;

			// Token: 0x0400AE25 RID: 44581
			private IAsyncResult m_innerResult;

			// Token: 0x0400AE26 RID: 44582
			private SqlConnection m_connection;

			// Token: 0x0400AE27 RID: 44583
			private SPSqlCommand m_command;

			// Token: 0x0400AE28 RID: 44584
			private AsyncCallback m_callback;

			// Token: 0x0400AE29 RID: 44585
			private ManualResetEvent m_mre;

			// Token: 0x0400AE2A RID: 44586
			private IDisposable m_diagCtx;
		}
	}
}
