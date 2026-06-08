using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPMemoryData : IDisposable
{
	[ThreadStatic]
	private static SPMemoryData s_ActiveData;

	private SPMemoryData m_LastActiveData;

	private bool m_IsStarted;

	private bool m_IsDisposed;

	private int m_ThreadId;

	private ulong m_ManagedBytes;

	private ulong m_ManagedBytesLOH;

	private ulong m_NativeBytes;

	private Guid m_Guid = Guid.NewGuid();

	private SPMemoryCounter m_MemoryCounter;

	private SPMemoryCounter OwnerMemoryCounter => m_MemoryCounter;

	private bool IsPaused
	{
		get
		{
			SPMemoryData lastActiveData = s_ActiveData;
			while (lastActiveData != null)
			{
				lastActiveData = lastActiveData.m_LastActiveData;
				if (lastActiveData == this)
				{
					return true;
				}
			}
			return false;
		}
	}

	public SPMemoryData(SPMemoryCounter counter)
	{
		ULS.SendTraceWithCallStackTag(1860492u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.VerboseEx, "Constructing SPMemoryData [{0}]...", m_Guid);
		if (s_ActiveData != null)
		{
			s_ActiveData.Stop();
		}
		m_LastActiveData = s_ActiveData;
		s_ActiveData = this;
		s_ActiveData.Start();
		m_MemoryCounter = counter;
	}

	public void Dispose()
	{
		ULS.SendTraceWithCallStackTag(1860493u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.VerboseEx, "Disposing SPMemoryData [{0}]...", m_Guid);
		if (s_ActiveData == this)
		{
			s_ActiveData.Stop();
			SPMemoryData lastActiveData = m_LastActiveData;
			while (lastActiveData != null && lastActiveData.m_IsDisposed)
			{
				lastActiveData = lastActiveData.m_LastActiveData;
			}
			s_ActiveData = lastActiveData;
			m_LastActiveData = null;
			if (s_ActiveData != null)
			{
				s_ActiveData.Start();
			}
		}
		else if (IsPaused)
		{
			ULS.SendTraceWithCallStackTag(1860494u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Disposing SPMemoryData [{0}] is paused on this thread, corresponding SPMonitoredScope objects probably disposed out of order", m_Guid);
		}
		else if (m_ThreadId != SPKernel32.GetCurrentThreadId())
		{
			ULS.SendTraceWithCallStackTag(1860495u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Disposing SPMemoryData [{0}] is not active on this thread, because we have switched threads [Constructing Thread: 0x{1:X4}] [Disposing Thread: 0x{2:X4}]", m_Guid, m_ThreadId, SPKernel32.GetCurrentThreadId());
		}
		else
		{
			ULS.SendTraceWithCallStackTag(1311554u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Disposing SPMemoryData [{0}] is not active on this thread [Active: {1}] [LastActive: {2}]", m_Guid, (s_ActiveData != null) ? s_ActiveData.m_Guid : Guid.Empty, (m_LastActiveData != null) ? m_LastActiveData.m_Guid : Guid.Empty);
		}
		m_IsDisposed = true;
		GC.SuppressFinalize(this);
	}

	private void Start()
	{
		ULS.SendTraceWithCallStackTag(1860496u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.VerboseEx, "Starting SPMemoryData [{0}] gathering...", m_Guid);
		if (s_ActiveData != this)
		{
			ULS.SendTraceTag(1311555u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "This SPMemoryData is not active on this thread, cannot start data collection");
			return;
		}
		if (m_IsStarted)
		{
			ULS.SendTraceTag(1311556u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "This SPMemoryData has already started data collection, cannot restart at this time");
			return;
		}
		m_IsStarted = true;
		m_ThreadId = SPKernel32.GetCurrentThreadId();
		m_ManagedBytes = ManagedMemoryCounting.GetCountOfManagedBytesAllocatedOnCurrentThread(onlyLOH: false);
		m_ManagedBytesLOH = ManagedMemoryCounting.GetCountOfManagedBytesAllocatedOnCurrentThread(onlyLOH: true);
		m_NativeBytes = 0uL;
	}

	private void Stop()
	{
		ULS.SendTraceWithCallStackTag(1860497u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.VerboseEx, "Stopping SPMemoryData [{0}] gathering...", m_Guid);
		if (s_ActiveData != this)
		{
			ULS.SendTraceTag(1311557u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "This SPMemoryData is not active on this thread, cannot stop data collection");
			return;
		}
		if (!m_IsStarted)
		{
			ULS.SendTraceTag(1311558u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "This SPMemoryData has not yet started data collection, cannot stop at this time");
			return;
		}
		m_IsStarted = false;
		int currentThreadId = SPKernel32.GetCurrentThreadId();
		if (currentThreadId != m_ThreadId)
		{
			ULS.SendTraceWithCallStackTag(1311559u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "The SPMemoryData [{0}] counter starts and stops on different threads. [Start Thread: 0x{1:X4}] [Stop Thread: 0x{2:X4}]", m_Guid, m_ThreadId, currentThreadId);
			return;
		}
		ulong countOfManagedBytesAllocatedOnCurrentThread = ManagedMemoryCounting.GetCountOfManagedBytesAllocatedOnCurrentThread(onlyLOH: false);
		m_ManagedBytes = ((countOfManagedBytesAllocatedOnCurrentThread > m_ManagedBytes) ? (countOfManagedBytesAllocatedOnCurrentThread - m_ManagedBytes) : 0);
		ulong countOfManagedBytesAllocatedOnCurrentThread2 = ManagedMemoryCounting.GetCountOfManagedBytesAllocatedOnCurrentThread(onlyLOH: true);
		m_ManagedBytesLOH = ((countOfManagedBytesAllocatedOnCurrentThread2 > m_ManagedBytesLOH) ? (countOfManagedBytesAllocatedOnCurrentThread2 - m_ManagedBytesLOH) : 0);
		if (OwnerMemoryCounter != null && OwnerMemoryCounter.OwnerScope != null)
		{
			AddDataToScope(OwnerMemoryCounter.OwnerScope, (long)m_ManagedBytes, (long)m_ManagedBytesLOH, (long)m_NativeBytes);
		}
		else
		{
			ULS.SendTraceWithCallStackTag(6695048u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, string.Format("SPMemoryData has {0} is null.", (OwnerMemoryCounter == null) ? "Owner Counter" : "Owner Scope"));
		}
	}

	internal static void AddDataToScope(SPMonitoredScope scope, long? managedBytes, long? managedBytesLOH, long? nativeBytes = null)
	{
		while (scope != null)
		{
			SPMemoryCounter monitor = scope.GetMonitor<SPMemoryCounter>();
			if (monitor != null)
			{
				monitor.IncrementManagedBytes(managedBytes ?? 0);
				monitor.IncrementManagedBytesLOH(managedBytesLOH ?? 0);
				monitor.IncrementNativeBytes(nativeBytes ?? 0);
			}
			scope = scope.Parent;
		}
	}
}
