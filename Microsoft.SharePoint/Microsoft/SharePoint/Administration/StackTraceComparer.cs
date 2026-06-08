using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BEC RID: 3052
	internal class StackTraceComparer : IEqualityComparer<StackTrace>
	{
		// Token: 0x170026FA RID: 9978
		// (get) Token: 0x06008367 RID: 33639 RVA: 0x003AD10E File Offset: 0x003AB30E
		public static StackTraceComparer Default
		{
			get
			{
				return StackTraceComparer.defaultInstance;
			}
		}

		// Token: 0x06008368 RID: 33640 RVA: 0x003AD118 File Offset: 0x003AB318
		private static int GetThrottledFrameCount(StackTrace obj)
		{
			int num = obj.FrameCount;
			if (num > 128)
			{
				num = 128;
			}
			return num;
		}

		// Token: 0x06008369 RID: 33641 RVA: 0x003AD13C File Offset: 0x003AB33C
		public bool Equals(StackTrace x, StackTrace y)
		{
			int throttledFrameCount = StackTraceComparer.GetThrottledFrameCount(x);
			if (throttledFrameCount != StackTraceComparer.GetThrottledFrameCount(y))
			{
				return false;
			}
			for (int i = 0; i < throttledFrameCount; i++)
			{
				if (x.GetFrame(i).GetMethod() != y.GetFrame(i).GetMethod())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600836A RID: 33642 RVA: 0x003AD18C File Offset: 0x003AB38C
		public int GetHashCode(StackTrace obj)
		{
			int throttledFrameCount = StackTraceComparer.GetThrottledFrameCount(obj);
			return throttledFrameCount * (obj.GetFrame(throttledFrameCount / 3).GetMethod().GetHashCode() + obj.GetFrame(throttledFrameCount / 4).GetMethod().GetHashCode());
		}

		// Token: 0x040049DA RID: 18906
		private const int MaxStackFrames = 128;

		// Token: 0x040049DB RID: 18907
		private static StackTraceComparer defaultInstance = new StackTraceComparer();
	}
}
