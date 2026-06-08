using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal class NotificationManager
{
	internal class AsyncArgs : AsyncArgsWithCallback<AsyncArgs>
	{
		private ExcelServerThreadPool.ExecutionState m_executionState;

		private NotificationManager m_manager;

		private bool m_aborted;

		private bool m_unregisterFromSharedContext;

		internal bool UnregisterFromSharedContext
		{
			get
			{
				return m_unregisterFromSharedContext;
			}
			set
			{
				m_unregisterFromSharedContext = value;
			}
		}

		internal bool WasAborted
		{
			get
			{
				return m_aborted;
			}
			set
			{
				m_aborted = value;
			}
		}

		internal ExcelServerThreadPool.ExecutionState ExecutionState
		{
			get
			{
				return m_executionState;
			}
			set
			{
				m_executionState = value;
			}
		}

		internal AsyncArgs(NotificationManager manager)
		{
			m_manager = manager;
		}

		internal void ThreadPoolCallback(object o)
		{
			try
			{
				if (UnregisterFromSharedContext)
				{
					ManagedContext.Current.SharedContext.UnregisterAbortEvent(CallableAbortDelegate);
				}
				OneTimeCallback(this);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(78616u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "NotificationManager.AsyncArgs.IssueCallback: Failed to issue callback. Error was: {0}", ex);
				throw;
			}
			finally
			{
				Dispose();
			}
		}

		internal void CallableAbortDelegate()
		{
			if (m_manager.UnregisterListener(this))
			{
				WasAborted = true;
				IssueCallback();
			}
		}

		internal void IssueCallback()
		{
			ExcelServerThreadPool.QueueUserWorkItem(ThreadPoolCallback, null, ExecutionState);
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}
	}

	internal static readonly object InvalidListener = new object();

	private volatile bool m_signalled;

	private bool m_lastListenerGone;

	private List<AsyncArgs> m_listeners = new List<AsyncArgs>();

	private LockInfo m_lock = new LockInfo();

	private IAbortable m_abortable;

	internal bool Signalled => m_signalled;

	internal NotificationManager(IAbortable abortable)
	{
		m_abortable = abortable;
	}

	internal object RegisterListener(AsyncHandler<AsyncArgs> callback, object userState, bool registerAbortWithSharedContext)
	{
		AsyncArgs asyncArgs = null;
		bool flag = false;
		using (new ExcelServerLock(m_lock))
		{
			if (!m_lastListenerGone)
			{
				asyncArgs = new AsyncArgs(this);
				asyncArgs.SetCallback(callback);
				asyncArgs.UserState = userState;
				if (m_signalled)
				{
					flag = true;
				}
				else
				{
					asyncArgs.ExecutionState = ExcelServerThreadPool.CreateDeferredQueuableExecutionState();
					m_listeners.Add(asyncArgs);
					if (registerAbortWithSharedContext)
					{
						ManagedContext current = ManagedContext.Current;
						if (current != null)
						{
							asyncArgs.UnregisterFromSharedContext = true;
							current.SharedContext.RegisterAbortEvent(asyncArgs.CallableAbortDelegate);
						}
					}
				}
			}
		}
		if (flag)
		{
			asyncArgs.OneTimeCallback(asyncArgs);
			asyncArgs.Dispose();
		}
		return (asyncArgs == null) ? InvalidListener : asyncArgs;
	}

	internal object RegisterListener(AsyncHandler<AsyncArgs> callback, object userState)
	{
		return RegisterListener(callback, userState, registerAbortWithSharedContext: false);
	}

	internal bool UnregisterListener(object cookie)
	{
		using (new ExcelServerLock(m_lock))
		{
			if (!m_listeners.Remove((AsyncArgs)cookie))
			{
				return false;
			}
			if (m_listeners.Count == 0)
			{
				m_lastListenerGone = true;
				if (m_abortable != null)
				{
					m_abortable.Abort();
				}
			}
		}
		return true;
	}

	internal void Signal()
	{
		AsyncArgs[] array = null;
		using (new ExcelServerLock(m_lock))
		{
			array = m_listeners.ToArray();
			m_signalled = true;
			m_listeners.Clear();
		}
		AsyncArgs[] array2 = array;
		foreach (AsyncArgs asyncArgs in array2)
		{
			asyncArgs.IssueCallback();
		}
	}
}
