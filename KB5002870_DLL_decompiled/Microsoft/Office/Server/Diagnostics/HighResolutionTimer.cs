using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.Office.Server.Diagnostics;

internal sealed class HighResolutionTimer
{
	[SuppressUnmanagedCodeSecurity]
	internal class NativeMethods
	{
		[DllImport("KERNEL32")]
		internal static extern bool QueryPerformanceCounter(out long performanceCount);

		[DllImport("Kernel32.dll")]
		internal static extern bool QueryPerformanceFrequency(out long frequency);
	}

	private long start;

	private long stop;

	private long frequency;

	private double multiplier = 1000000000.0;

	public HighResolutionTimer()
	{
		long num = 0L;
		if (!NativeMethods.QueryPerformanceFrequency(out num))
		{
			throw new Exception();
		}
		frequency = num;
	}

	public void Start()
	{
		NativeMethods.QueryPerformanceCounter(out start);
	}

	public void Stop()
	{
		NativeMethods.QueryPerformanceCounter(out stop);
	}

	public double Duration(int iterations)
	{
		return (double)checked(stop - start) * multiplier / (double)frequency / (double)iterations;
	}
}
