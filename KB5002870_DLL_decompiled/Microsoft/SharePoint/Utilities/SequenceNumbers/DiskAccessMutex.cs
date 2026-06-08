using System;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers;

internal class DiskAccessMutex : IDisposable
{
	private Mutex mutex;

	private static readonly MutexAccessRule AccessRule = new MutexAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), MutexRights.Modify | MutexRights.Synchronize, AccessControlType.Allow);

	private static readonly TimeSpan DefaultAcquisitionTimeout = new TimeSpan(0, 0, 1);

	public bool IsAcquired { get; private set; }

	public DiskAccessMutex(string mutexName)
		: this(mutexName, DefaultAcquisitionTimeout)
	{
	}

	public DiskAccessMutex(string mutexName, TimeSpan acquisitionTimeout)
	{
		MutexSecurity mutexSecurity = new MutexSecurity();
		mutexSecurity.AddAccessRule(AccessRule);
		mutex = new Mutex(initiallyOwned: false, mutexName, out var _, mutexSecurity);
		IsAcquired = false;
		try
		{
			if (mutex.WaitOne(acquisitionTimeout))
			{
				IsAcquired = true;
			}
		}
		catch (AbandonedMutexException)
		{
			ULS.SendTraceTag(21608092u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Acquired the mutex {0} after it was abanadoned by another process.", mutexName);
			IsAcquired = true;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(21608093u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Acquiring the mutex {0} failed with exception: {1}", mutexName, ex2.ToString());
		}
	}

	public void Dispose()
	{
		if (IsAcquired)
		{
			mutex.ReleaseMutex();
			IsAcquired = false;
		}
	}
}
