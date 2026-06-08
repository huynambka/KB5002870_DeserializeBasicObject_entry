using System;
using System.Threading;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class WebServiceAsyncResult : MandatoryDisposeObject, IAsyncResult
{
	private object m_asyncState;

	private bool m_completedSynchronously;

	private bool m_isComplete;

	private Exception m_exception;

	private ManualResetEvent m_event;

	private LockInfo m_lock = new LockInfo();

	public object AsyncState => m_asyncState;

	public WaitHandle AsyncWaitHandle
	{
		get
		{
			if (m_event == null)
			{
				using (new ExcelServerLock(m_lock))
				{
					if (m_event == null)
					{
						m_event = new ManualResetEvent(IsCompleted);
					}
				}
			}
			return m_event;
		}
	}

	public bool CompletedSynchronously => m_completedSynchronously;

	public bool IsCompleted => m_isComplete;

	internal Exception Exception
	{
		get
		{
			return m_exception;
		}
		set
		{
			m_exception = value;
		}
	}

	internal WebServiceAsyncResult()
	{
	}

	internal void SetAsyncState(object state)
	{
		m_asyncState = state;
	}

	internal void SetComplete(bool value)
	{
		using (new ExcelServerLock(m_lock))
		{
			m_isComplete = value;
			if (value && m_event != null)
			{
				m_event.Set();
			}
		}
	}

	internal void SetCompletedSynchronously(bool value)
	{
		m_completedSynchronously = value;
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && m_event != null)
			{
				m_event.Close();
				m_event = null;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}
}
