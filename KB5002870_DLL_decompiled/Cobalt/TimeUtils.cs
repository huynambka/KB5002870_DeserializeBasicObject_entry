using System.Diagnostics;

namespace Cobalt;

public static class TimeUtils
{
	public static ulong ElapsedNsec(this Stopwatch stopwatch)
	{
		return checked((ulong)((double)stopwatch.ElapsedTicks * 1000000000.0 / (double)Stopwatch.Frequency));
	}

	public static ulong NanosecToMsec(ulong nanosec)
	{
		return nanosec / 1000000;
	}

	public static double NanosecToFloatMsec(ulong nanosec)
	{
		return (double)nanosec / 1000000.0;
	}
}
