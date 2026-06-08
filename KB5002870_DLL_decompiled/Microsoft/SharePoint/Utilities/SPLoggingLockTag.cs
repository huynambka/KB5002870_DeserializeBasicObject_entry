using System;
using System.Diagnostics;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

public class SPLoggingLockTag : IDisposable
{
	private const int DefaultLoggingThreshold = 100;

	private const int ForceCallStackLogging = 250;

	internal static readonly ULSCat DefaultUlsCategory = ULSCat.msoulscat_WSS_General;

	private int m_lockWaitStart;

	private int m_lockWaitEnd;

	private int m_lockHoldEnd;

	private uint m_tagID;

	private object m_lockObj;

	internal SPLoggingLockTag()
		: this(0u)
	{
	}

	internal SPLoggingLockTag(uint tagID)
		: this(tagID, new object())
	{
	}

	public SPLoggingLockTag(uint tagID, object obj)
	{
		m_lockWaitStart = Environment.TickCount;
		m_tagID = tagID;
		m_lockObj = obj;
		Monitor.Enter(m_lockObj);
		m_lockWaitEnd = Environment.TickCount;
		int num = DiffTickcounts(m_lockWaitStart, m_lockWaitEnd);
		if (num > 0)
		{
			SPLockWaitCounter.IncrementValue(num, TaggingUtilities.GetTagFromiTag(m_tagID));
		}
		if (num > 100)
		{
			ULS.SendTraceTag(m_tagID, DefaultUlsCategory, ULSTraceLevel.Unexpected, "SPLoggingLock waited {0} milliseconds to acquire lock. Call stack: {1}", num, (ULS.ShouldTrace(DefaultUlsCategory, ULSTraceLevel.Verbose) || num > 250) ? new StackTrace(fNeedFileInfo: true).ToString() : "(not slow enough for stack trace)");
		}
	}

	private static int DiffTickcounts(int first, int second)
	{
		if (first >= second)
		{
			return second - int.MinValue + (int.MaxValue - first);
		}
		return second - first;
	}

	public void Dispose()
	{
		Monitor.Exit(m_lockObj);
		m_lockHoldEnd = Environment.TickCount;
		int num = DiffTickcounts(m_lockWaitEnd, m_lockHoldEnd);
		if (num > 100)
		{
			ULS.SendTraceTag(m_tagID, DefaultUlsCategory, ULSTraceLevel.Unexpected, "SPLoggingLock held lock for {0} milliseconds. Call stack: {1}", num, (ULS.ShouldTrace(DefaultUlsCategory, ULSTraceLevel.Verbose) || num > 250) ? new StackTrace(fNeedFileInfo: true).ToString() : "(not slow enough  for stack trace)");
		}
	}
}
