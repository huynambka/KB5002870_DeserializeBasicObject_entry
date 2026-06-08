using System;

namespace Cobalt;

public static class DateTimeNow
{
	public static DateTime GetUtc()
	{
		return DateTimeNowOverride.UtcNow;
	}

	public static DateTime GetLocal()
	{
		return DateTimeNowOverride.Now;
	}
}
