using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer;

internal class AsyncSqlSession : SqlSession
{
	public class AsyncReaderRequest : IAsyncResult, IDisposable
	{
		private object m_state;

		private IAsyncResult m_innerResult;

		private SqlConnection m_connection;

		private SPSqlCommand m_command;

		private AsyncCallback m_callback;

		private ManualResetEvent m_mre;

		private IDisposable m_diagCtx;

		internal IAsyncResult InnerResult
		{
			get
			{
				if (m_mre == null)
				{
					throw new ObjectDisposedException(GetType().ToString());
				}
				m_mre.WaitOne();
				return m_innerResult;
			}
		}

		internal SqlConnection Connection => m_connection;

		internal SPSqlCommand Command
		{
			get
			{
				return m_command;
			}
			set
			{
				m_command = value;
			}
		}

		internal SqlQueryData SqlMonitoringData { get; private set; }

		internal SPAggregateResourceTally AggregateResourceTally { get; private set; }

		public virtual object AsyncState => m_state;

		public virtual WaitHandle AsyncWaitHandle => InnerResult.AsyncWaitHandle;

		public virtual bool CompletedSynchronously => InnerResult.CompletedSynchronously;

		public virtual bool IsCompleted => InnerResult.IsCompleted;

		internal AsyncReaderRequest(object state, SqlConnection connection, SPSqlCommand command, AsyncCallback callback, SPDiagnosticsState diagState, SPMonitoredScope parentScope)
		{
			m_diagCtx = new SPAsyncThreadDiagnosticsContext(diagState);
			m_state = state;
			m_connection = connection;
			m_command = command;
			m_callback = callback;
			m_mre = new ManualResetEvent(initialState: false);
			SqlMonitoringData = new SqlQueryData(parentScope);
			AggregateResourceTally = SPAggregateResourceTally.Current;
		}

		public virtual void Dispose()
		{
			if (m_mre != null)
			{
				m_mre.Close();
				m_mre = null;
			}
			SqlMonitoringData.Dispose();
			if (m_diagCtx != null)
			{
				m_diagCtx.Dispose();
				m_diagCtx = null;
			}
		}

		internal void SetReady(IAsyncResult ar)
		{
			if (m_mre == null)
			{
				throw new ObjectDisposedException(GetType().ToString());
			}
			m_innerResult = ar;
			m_mre.Set();
		}

		internal void MakeCallback()
		{
			m_callback(this);
		}
	}

	private readonly TaskCompletionSource<int> _taskCompletionSource;

	private static readonly Guid BlobReaderAsyncExceptionSettingKillSwitch = new Guid("51018847-a0e2-4d6c-9668-acf0ceaa681c");

	internal static readonly LazyEvaluatedProperty<bool> BlobReaderAsyncExceptionSettingKillSwitchIsActivated = new LazyEvaluatedProperty<bool>(() => SPKillSwitch.IsActivated(BlobReaderAsyncExceptionSettingKillSwitch, "2/8/2018", "SNAP_BlobReaderAsyncExceptionSettingKillSwitch"), TimeSpan.FromSeconds(30.0));

	internal AsyncSqlSession(SqlSession sessionInner, TaskCompletionSource<int> taskCompletionSource = null)
		: base(sessionInner)
	{
		base.AsynchronousProcessing = true;
		_taskCompletionSource = taskCompletionSource;
	}

	internal IAsyncResult BeginExecuteReader(object state, AsyncCallback callback, SPSqlCommand command, CommandBehavior behavior, SPDiagnosticsState diagState, SPMonitoredScope parentScope)
	{
		if (command == null)
		{
			throw new ArgumentNullException("command");
		}
		AsyncReaderRequest asyncReaderRequest = null;
		SqlConnection sqlConnection = null;
		OnExecuteReader(ref behavior);
		try
		{
			sqlConnection = OpenConnection();
			OnPreExecuteCommand(command);
			((SqlCommand)command).Connection = sqlConnection;
			asyncReaderRequest = new AsyncReaderRequest(state, sqlConnection, command, callback, diagState, parentScope);
			AsyncCallback callback2 = OnExecuteAsyncReader;
			IAsyncResult ready = ((SqlCommand)command).BeginExecuteReader(callback2, asyncReaderRequest, behavior);
			asyncReaderRequest.SetReady(ready);
			return asyncReaderRequest;
		}
		catch (Exception exception)
		{
			try
			{
				if (_taskCompletionSource != null && !BlobReaderAsyncExceptionSettingKillSwitchIsActivated.Value)
				{
					_taskCompletionSource.SetException(exception);
				}
				LogException(exception, command);
			}
			finally
			{
				((SqlCommand)command).Connection = null;
				CloseConnection(sqlConnection);
			}
			throw;
		}
	}

	protected override void OnExecuteReader(ref CommandBehavior behavior)
	{
		base.OnExecuteReader(ref behavior);
	}

	protected override void OnPreExecuteCommand(SqlCommand command)
	{
		base.OnPreExecuteCommand(command);
	}

	private void OnExecuteAsyncReader(IAsyncResult ar)
	{
		try
		{
			AsyncReaderRequest asyncReaderRequest = (AsyncReaderRequest)ar.AsyncState;
			if (asyncReaderRequest == null)
			{
				return;
			}
			using (SPAggregateResourceTally.EstablishExisting(asyncReaderRequest.AggregateResourceTally))
			{
				try
				{
					SPThreadContext.Set(asyncReaderRequest.SqlMonitoringData);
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
			CloseConnection(asyncReaderRequest.Connection);
		}
		catch (Exception ex)
		{
			try
			{
				ULS.SendTraceTag(1731227759u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "OnExecuteAsyncReader caught an unexpected exception {0}", ex.ToString());
				if (_taskCompletionSource != null && !BlobReaderAsyncExceptionSettingKillSwitchIsActivated.Value)
				{
					_taskCompletionSource.SetException(ex);
				}
			}
			catch
			{
			}
		}
	}

	internal SqlDataReader EndExecuteReader(IAsyncResult ar)
	{
		try
		{
			SqlDataReader result = null;
			if (ar is AsyncReaderRequest asyncReaderRequest)
			{
				SqlCommand sqlCommand = asyncReaderRequest.Command;
				IAsyncResult innerResult = asyncReaderRequest.InnerResult;
				using (innerResult.AsyncWaitHandle)
				{
					result = sqlCommand.EndExecuteReader(innerResult);
				}
				base.OnPostExecuteCommand(sqlCommand, asyncReaderRequest.SqlMonitoringData);
			}
			return result;
		}
		catch (Exception exception)
		{
			if (_taskCompletionSource != null && !BlobReaderAsyncExceptionSettingKillSwitchIsActivated.Value)
			{
				_taskCompletionSource.SetException(exception);
			}
			throw;
		}
	}
}
