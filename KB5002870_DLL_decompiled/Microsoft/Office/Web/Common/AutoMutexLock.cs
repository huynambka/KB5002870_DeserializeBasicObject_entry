using System;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;

namespace Microsoft.Office.Web.Common;

public class AutoMutexLock : IDisposable
{
	private Mutex _mutex;

	private bool _hasLock;

	public AutoMutexLock(string name)
	{
		MutexSecurity mutexSecurity = new MutexSecurity();
		mutexSecurity.AddAccessRule(new MutexAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), MutexRights.FullControl, AccessControlType.Allow));
		_mutex = new Mutex(initiallyOwned: false, name, out var _, mutexSecurity);
	}

	public bool TryGetLock(int millisecondsTimeout)
	{
		if (_hasLock)
		{
			return true;
		}
		try
		{
			_hasLock = _mutex.WaitOne(millisecondsTimeout);
		}
		catch (AbandonedMutexException)
		{
			_hasLock = true;
		}
		return _hasLock;
	}

	~AutoMutexLock()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && _mutex != null)
		{
			if (_hasLock)
			{
				_mutex.ReleaseMutex();
			}
			_mutex.Dispose();
			_mutex = null;
			_hasLock = false;
		}
	}
}
