using System;
using System.Diagnostics;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

internal class SPReaderWriterLock : ISPReaderWriterLock, IDisposable
{
	private class SPReaderWriterLockScope : IDisposable
	{
		private SPReaderWriterLock m_Lock;

		private bool m_IsReaderLock;

		private bool m_IsUpgradable;

		private bool m_Disposed;

		private int m_TickStart;

		public SPReaderWriterLockScope(SPReaderWriterLock myLock, bool isReaderLock, bool isUpgradable)
		{
			m_IsReaderLock = isReaderLock;
			m_IsUpgradable = isUpgradable;
			m_Lock = myLock;
			m_TickStart = Environment.TickCount & 0x7FFFFFFF;
		}

		public void Dispose()
		{
			if (m_Disposed)
			{
				return;
			}
			if (m_IsReaderLock)
			{
				if (m_IsUpgradable)
				{
					m_Lock.m_Lock.ExitUpgradeableReadLock();
				}
				else
				{
					m_Lock.m_Lock.ExitReadLock();
				}
			}
			else
			{
				m_Lock.m_Lock.ExitWriteLock();
			}
			if (m_Lock.LogDuration >= 0)
			{
				int num = checked((Environment.TickCount & 0x7FFFFFFF) - m_TickStart);
				if (num > m_Lock.LogDuration)
				{
					ULS.SendTraceTag(1872706u, m_Lock.UlsCategory, ULSTraceLevel.Unexpected, "SPReaderWriterLock named [{0}] held for {1} milliseconds. Call stack: {2}", m_Lock.Name, num, (ULS.ShouldTrace(m_Lock.UlsCategory, ULSTraceLevel.Verbose) || num > 250) ? new StackTrace(fNeedFileInfo: true).ToString() : "(enable Verbose for stack trace)");
				}
			}
			m_Disposed = true;
			GC.SuppressFinalize(this);
		}
	}

	private const int DefaultTimeOut = -1;

	private const int DefaultLoggingThreshold = 5000;

	private const int ForceCallStackLogging = 250;

	internal static readonly ULSCat DefaultUlsCategory = ULSCat.msoulscat_OSRV_General;

	private ReaderWriterLockSlim m_Lock;

	private string m_LockName;

	private Action UlsSendTraceTagAction;

	internal int TimeOut { get; set; }

	internal int LogDuration { get; set; }

	internal bool SendUlsLog { get; set; }

	internal ULSCat UlsCategory { get; set; }

	public bool IsReaderLockHeld => m_Lock.IsReadLockHeld;

	public bool IsWriterLockHeld => m_Lock.IsWriteLockHeld;

	internal string Name => m_LockName;

	internal SPReaderWriterLock(string lockName)
		: this(lockName, DefaultUlsCategory, -1, LockRecursionPolicy.NoRecursion, 5000)
	{
	}

	internal SPReaderWriterLock(string lockName, LockRecursionPolicy recursionPolicy, int LogDuration)
		: this(lockName, DefaultUlsCategory, -1, recursionPolicy, LogDuration)
	{
	}

	internal SPReaderWriterLock(string lockName, LockRecursionPolicy recursionPolicy, int timeout, int LogDuration)
		: this(lockName, DefaultUlsCategory, timeout, recursionPolicy, LogDuration)
	{
	}

	internal SPReaderWriterLock(string lockName, ULSCat ulsCategory, int timeOut, LockRecursionPolicy recursionPolicy)
		: this(lockName, ulsCategory, timeOut, recursionPolicy, 5000)
	{
	}

	internal SPReaderWriterLock(string lockName, ULSCat ulsCategory, int timeOut, LockRecursionPolicy recursionPolicy, int logDuration)
		: this(lockName, ulsCategory, timeOut, recursionPolicy, logDuration, null)
	{
	}

	internal SPReaderWriterLock(string lockName, ULSCat ulsCategory, int timeOut, LockRecursionPolicy recursionPolicy, int logDuration, Action ulsSendTraceTagAction)
	{
		m_LockName = lockName;
		UlsCategory = ulsCategory;
		SendUlsLog = true;
		LogDuration = logDuration;
		m_Lock = new ReaderWriterLockSlim(recursionPolicy);
		TimeOut = timeOut;
		UlsSendTraceTagAction = ulsSendTraceTagAction;
	}

	public static ISPReaderWriterLock Create(string lockName)
	{
		return new SPReaderWriterLock(lockName);
	}

	public static ISPReaderWriterLock Create(string lockName, ULSCat ulsCategory, int timeOut, LockRecursionPolicy recursionPolicy)
	{
		return new SPReaderWriterLock(lockName, ulsCategory, timeOut, recursionPolicy);
	}

	public static ISPReaderWriterLock Create(string lockName, ULSCat ulsCategory, int timeOut, LockRecursionPolicy recursionPolicy, int logDuration)
	{
		return new SPReaderWriterLock(lockName, ulsCategory, timeOut, recursionPolicy, logDuration);
	}

	public static ISPReaderWriterLock Create(string lockName, ULSCat ulsCategory, int timeOut, LockRecursionPolicy recursionPolicy, int logDuration, Action ulsSendTraceTagAction)
	{
		return new SPReaderWriterLock(lockName, ulsCategory, timeOut, recursionPolicy, logDuration, ulsSendTraceTagAction);
	}

	public IDisposable AcquireReaderLock()
	{
		return AcquireLock(readerLock: true, upgradable: false);
	}

	public IDisposable AcquireUpgradableReaderLock()
	{
		return AcquireLock(readerLock: true, upgradable: true);
	}

	public IDisposable AcquireWriterLock()
	{
		return AcquireLock(readerLock: false, upgradable: false);
	}

	public IDisposable TryAcquireWriterLock()
	{
		return AcquireLock(readerLock: false, upgradable: false, throwException: false);
	}

	public void Dispose()
	{
		if (m_Lock != null)
		{
			m_Lock.Dispose();
			m_Lock = null;
			GC.SuppressFinalize(this);
		}
	}

	[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
	internal IDisposable AcquireLock(bool readerLock, bool upgradable)
	{
		return AcquireLock(readerLock, upgradable, throwException: true);
	}

	[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
	internal IDisposable AcquireLock(bool readerLock, bool upgradable, bool throwException)
	{
		int num = Environment.TickCount & 0x7FFFFFFF;
		bool flag = false;
		SPReaderWriterLockScope result = null;
		try
		{
			flag = ((!readerLock) ? m_Lock.TryEnterWriteLock(TimeOut) : ((!upgradable) ? m_Lock.TryEnterReadLock(TimeOut) : m_Lock.TryEnterUpgradeableReadLock(TimeOut)));
			if (!flag && throwException)
			{
				throw new TimeoutException();
			}
		}
		catch (ThreadAbortException)
		{
			if (throwException)
			{
				throw;
			}
		}
		catch (Exception ex2)
		{
			if (SendUlsLog)
			{
				ULS.SendTraceTag(1872673u, UlsCategory, ULSTraceLevel.Monitorable, "Possible deadlock detected while acquiring a {0} SPReaderWriterLock named {1}: {2}", readerLock ? "reader" : "writer", m_LockName, ex2.Message);
				ULS.SendExceptionTag(1872674u, UlsCategory, ex2, "Acquiring an SPReaderWriterLock");
			}
			if (throwException)
			{
				throw;
			}
		}
		finally
		{
			if (flag)
			{
				result = new SPReaderWriterLockScope(this, readerLock, upgradable);
			}
			if (LogDuration >= 0)
			{
				int num2 = checked((Environment.TickCount & 0x7FFFFFFF) - num);
				if (num2 > 0 && !string.Equals(Name, "SPInitializeOnceLock"))
				{
					SPLockWaitCounter.IncrementValue((double)num2, Name);
				}
				if (num2 > LogDuration)
				{
					if (UlsSendTraceTagAction != null)
					{
						UlsSendTraceTagAction();
					}
					else if (Name == "CoauthTransitionTableLock" || Name == "CoauthTransitionTableUpdateFromCacheLock" || Name == "FileLockThrottler")
					{
						ULS.SendTraceTag(6379419u, UlsCategory, ULSTraceLevel.Unexpected, "SPReaderWriterLock named [{0}] waited {1} milliseconds to acquire lock. Call stack: {2}", Name, num2, (ULS.ShouldTrace(UlsCategory, ULSTraceLevel.Verbose) || num2 > 250) ? new StackTrace(fNeedFileInfo: true).ToString() : "(enable Verbose for stack trace)");
					}
					else
					{
						ULS.SendTraceTag(1872675u, UlsCategory, ULSTraceLevel.Unexpected, "SPReaderWriterLock named [{0}] waited {1} milliseconds to acquire lock. Call stack: {2}", Name, num2, (ULS.ShouldTrace(UlsCategory, ULSTraceLevel.Verbose) || num2 > 250) ? new StackTrace(fNeedFileInfo: true).ToString() : "(enable Verbose for stack trace)");
					}
				}
			}
		}
		return result;
	}
}
