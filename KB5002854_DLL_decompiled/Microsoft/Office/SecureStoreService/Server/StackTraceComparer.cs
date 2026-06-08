using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.Office.SecureStoreService.Server;

internal class StackTraceComparer : IEqualityComparer<StackTrace>
{
	private const int MaxStackFrames = 128;

	private static StackTraceComparer defaultInstance = new StackTraceComparer();

	public static StackTraceComparer Default => defaultInstance;

	private static int GetThrottledFrameCount(StackTrace obj)
	{
		int num = obj.FrameCount;
		if (num > 128)
		{
			num = 128;
		}
		return num;
	}

	public bool Equals(StackTrace x, StackTrace y)
	{
		int throttledFrameCount = GetThrottledFrameCount(x);
		if (throttledFrameCount != GetThrottledFrameCount(y))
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

	public int GetHashCode(StackTrace obj)
	{
		int throttledFrameCount = GetThrottledFrameCount(obj);
		return throttledFrameCount * (obj.GetFrame(throttledFrameCount / 3).GetMethod().GetHashCode() + obj.GetFrame(throttledFrameCount / 4).GetMethod().GetHashCode());
	}
}
