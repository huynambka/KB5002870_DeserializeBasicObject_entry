using System;
using System.Data.SqlClient;
using System.Threading;

namespace Microsoft.Office.Server.Search.Administration;

internal class AsyncReaderRequest : IAsyncResult, IDisposable
{
	private object m_state;

	private IAsyncResult m_innerResult;

	private SqlConnection m_connection;

	private SqlCommand m_command;

	private AsyncCallback m_callback;

	private ManualResetEvent m_mre;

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

	internal SqlCommand Command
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

	internal bool IsCallbackSet => m_callback != null;

	public virtual object AsyncState => m_state;

	public virtual WaitHandle AsyncWaitHandle => InnerResult.AsyncWaitHandle;

	public virtual bool CompletedSynchronously => InnerResult.CompletedSynchronously;

	public virtual bool IsCompleted => InnerResult.IsCompleted;

	internal AsyncReaderRequest(object state, SqlConnection connection, SqlCommand command, AsyncCallback callback)
	{
		m_state = state;
		m_connection = connection;
		m_command = command;
		m_callback = callback;
		m_mre = new ManualResetEvent(initialState: false);
	}

	public virtual void Dispose()
	{
		if (m_mre != null)
		{
			m_mre.Close();
			m_mre = null;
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
		if (m_callback != null)
		{
			m_callback(this);
		}
	}
}
