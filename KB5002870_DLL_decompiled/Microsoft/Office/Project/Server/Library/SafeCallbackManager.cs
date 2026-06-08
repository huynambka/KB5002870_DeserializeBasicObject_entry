using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Library;

internal class SafeCallbackManager : IDisposable
{
	private class UnregisterCallbackDelegateInfo
	{
		public Action<object> UnregisterCallbackDelegate { get; private set; }

		public object State { get; private set; }

		public UnregisterCallbackDelegateInfo(Action<object> action, object state)
		{
			UnregisterCallbackDelegate = action;
			State = state;
		}
	}

	private ReaderWriterLockSlim _rwlSlim = new ReaderWriterLockSlim();

	private List<UnregisterCallbackDelegateInfo> _unregisterCallbackDelegates = new List<UnregisterCallbackDelegateInfo>();

	private bool _disposed;

	public void RunCallbackAction(Action action, Func<bool> safePredicate)
	{
		using (new ReadLockWith(_rwlSlim))
		{
			try
			{
				if (!_disposed)
				{
					action();
				}
			}
			catch (ThreadAbortException ex)
			{
				ULS.SendTraceTag(2883603u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "safecallbackmanager: current thread was aborted, ignoring exception {0}", ex);
			}
			catch (Exception ex2)
			{
				if (safePredicate())
				{
					ULS.SendTraceTag(2883604u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "safecallbackmanager: safe predicate was true, ignoring exception {0}", ex2);
					NoteExceptionThrown(ex2);
					return;
				}
				if (Environment.HasShutdownStarted || AppDomain.CurrentDomain.IsFinalizingForUnload())
				{
					ULS.SendTraceTag(2883605u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "safecallbackmanager: process shutdown has started or current appdomain is unloading, ignoring exception {0}", ex2);
					NoteExceptionThrown(ex2);
					return;
				}
				ULS.SendTraceTag(2883606u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "safecallbackmanager: safe predicate was not true, rethrowing exception {0}", ex2);
				throw;
			}
		}
	}

	protected virtual void NoteExceptionThrown(Exception ex)
	{
	}

	public void RunCallbackAction(Action action)
	{
		RunCallbackAction(action, () => false);
	}

	public void AddUnregisterCallbackDelegate(Action<object> unregisterCallbackDelegate, object state)
	{
		using (new WriteLockWith(_rwlSlim))
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "SafeCallback");
			if (_unregisterCallbackDelegates != null)
			{
				UnregisterCallbackDelegateInfo item = new UnregisterCallbackDelegateInfo(unregisterCallbackDelegate, state);
				_unregisterCallbackDelegates.Add(item);
			}
		}
	}

	private void Dispose(bool disposing)
	{
		List<UnregisterCallbackDelegateInfo> list = null;
		using (new WriteLockWith(_rwlSlim))
		{
			if (_disposed)
			{
				return;
			}
			_disposed = true;
			list = _unregisterCallbackDelegates;
			_unregisterCallbackDelegates = null;
		}
		if (!disposing)
		{
			return;
		}
		foreach (UnregisterCallbackDelegateInfo item in list)
		{
			if (item != null && item.UnregisterCallbackDelegate != null)
			{
				item.UnregisterCallbackDelegate(item.State);
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
