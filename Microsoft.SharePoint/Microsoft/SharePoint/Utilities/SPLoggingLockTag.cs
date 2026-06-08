using System;
using System.Diagnostics;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FA0 RID: 8096
	public class SPLoggingLockTag : IDisposable
	{
		// Token: 0x06013F7A RID: 81786 RVA: 0x007BA66F File Offset: 0x007B886F
		internal SPLoggingLockTag()
			: this(0U)
		{
		}

		// Token: 0x06013F7B RID: 81787 RVA: 0x007BA678 File Offset: 0x007B8878
		internal SPLoggingLockTag(uint tagID)
			: this(tagID, new object())
		{
		}

		// Token: 0x06013F7C RID: 81788 RVA: 0x007BA688 File Offset: 0x007B8888
		public SPLoggingLockTag(uint tagID, object obj)
		{
			this.m_lockWaitStart = Environment.TickCount;
			this.m_tagID = tagID;
			this.m_lockObj = obj;
			Monitor.Enter(this.m_lockObj);
			this.m_lockWaitEnd = Environment.TickCount;
			int num = SPLoggingLockTag.DiffTickcounts(this.m_lockWaitStart, this.m_lockWaitEnd);
			if (num > 0)
			{
				SPLockWaitCounter.IncrementValue((double)num, TaggingUtilities.GetTagFromiTag(this.m_tagID));
			}
			if (num > 100)
			{
				ULS.SendTraceTag(this.m_tagID, SPLoggingLockTag.DefaultUlsCategory, ULSTraceLevel.Unexpected, "SPLoggingLock waited {0} milliseconds to acquire lock. Call stack: {1}", new object[]
				{
					num,
					(ULS.ShouldTrace(SPLoggingLockTag.DefaultUlsCategory, ULSTraceLevel.Verbose) || num > 250) ? new StackTrace(true).ToString() : "(not slow enough for stack trace)"
				});
			}
		}

		// Token: 0x06013F7D RID: 81789 RVA: 0x007BA74A File Offset: 0x007B894A
		private static int DiffTickcounts(int first, int second)
		{
			if (first >= second)
			{
				return second - int.MinValue + (int.MaxValue - first);
			}
			return second - first;
		}

		// Token: 0x06013F7E RID: 81790 RVA: 0x007BA764 File Offset: 0x007B8964
		public void Dispose()
		{
			Monitor.Exit(this.m_lockObj);
			this.m_lockHoldEnd = Environment.TickCount;
			int num = SPLoggingLockTag.DiffTickcounts(this.m_lockWaitEnd, this.m_lockHoldEnd);
			if (num > 100)
			{
				ULS.SendTraceTag(this.m_tagID, SPLoggingLockTag.DefaultUlsCategory, ULSTraceLevel.Unexpected, "SPLoggingLock held lock for {0} milliseconds. Call stack: {1}", new object[]
				{
					num,
					(ULS.ShouldTrace(SPLoggingLockTag.DefaultUlsCategory, ULSTraceLevel.Verbose) || num > 250) ? new StackTrace(true).ToString() : "(not slow enough  for stack trace)"
				});
			}
		}

		// Token: 0x0400D160 RID: 53600
		private const int DefaultLoggingThreshold = 100;

		// Token: 0x0400D161 RID: 53601
		private const int ForceCallStackLogging = 250;

		// Token: 0x0400D162 RID: 53602
		internal static readonly ULSCat DefaultUlsCategory = ULSCat.msoulscat_WSS_General;

		// Token: 0x0400D163 RID: 53603
		private int m_lockWaitStart;

		// Token: 0x0400D164 RID: 53604
		private int m_lockWaitEnd;

		// Token: 0x0400D165 RID: 53605
		private int m_lockHoldEnd;

		// Token: 0x0400D166 RID: 53606
		private uint m_tagID;

		// Token: 0x0400D167 RID: 53607
		private object m_lockObj;
	}
}
