using System;

namespace Cobalt;

public class TimeFormatter
{
	public static string InSeconds(ulong seconds)
	{
		return TimeSpan.FromSeconds(seconds).ToString();
	}
}
