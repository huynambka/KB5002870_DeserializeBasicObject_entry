using System;

namespace Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

internal static class Ticks
{
	private static long startTicks;

	internal static uint GetTicks32()
	{
		long ticks = DateTime.UtcNow.Ticks;
		if (startTicks == 0)
		{
			startTicks = ticks;
		}
		return checked((uint)((1 + ticks - startTicks) & 0x7FFFFFFF));
	}

	internal static long GetTicks64()
	{
		long unixTimestampInMs = GetUnixTimestampInMs();
		checked
		{
			unixTimestampInMs += 11644473600000L;
			return unixTimestampInMs * 10000;
		}
	}

	internal static long GetUnixTimestampInMs()
	{
		return checked((long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalMilliseconds);
	}
}
