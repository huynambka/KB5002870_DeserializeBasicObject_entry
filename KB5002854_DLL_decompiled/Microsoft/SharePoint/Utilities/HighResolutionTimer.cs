using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class HighResolutionTimer
{
	[SuppressUnmanagedCodeSecurity]
	private class NativeMethods
	{
		[DllImport("kernel32.dll")]
		public static extern int QueryPerformanceCounter(ref ulong count);

		[DllImport("kernel32.dll")]
		public static extern int QueryPerformanceFrequency(ref ulong frequency);
	}

	private static bool CounterIsSupported;

	private ulong ticksWhilePreviouslyRunning;

	private ulong startingValue;

	private static ulong frequency;

	private static double frequencyInNanoseconds;

	public ulong ElapsedTicks
	{
		get
		{
			ulong currentValue = CurrentValue;
			ulong num = 0uL;
			if (startingValue != 0)
			{
				num = ((currentValue >= startingValue) ? (currentValue - startingValue) : ((ulong)(-1L - (long)startingValue) + currentValue));
			}
			return ticksWhilePreviouslyRunning + num;
		}
	}

	public double ElapsedSeconds => (double)ElapsedTicks / (double)frequency;

	public double ElapsedNanoseconds => (double)ElapsedTicks / frequencyInNanoseconds;

	public static ulong Frequency => frequency;

	public static ulong CurrentValue
	{
		get
		{
			if (CounterIsSupported)
			{
				ulong count = 0uL;
				try
				{
					NativeMethods.QueryPerformanceCounter(ref count);
				}
				catch (Exception)
				{
				}
				return count;
			}
			return (ulong)Environment.TickCount;
		}
	}

	public static double CurrentSeconds
	{
		get
		{
			ulong currentValue = CurrentValue;
			return (double)currentValue / (double)frequency;
		}
	}

	public static double CurrentNanoseconds
	{
		get
		{
			ulong currentValue = CurrentValue;
			return (double)currentValue / frequencyInNanoseconds;
		}
	}

	static HighResolutionTimer()
	{
		frequency = 0uL;
		frequencyInNanoseconds = 0.0;
		if (NativeMethods.QueryPerformanceFrequency(ref frequency) == 0)
		{
			frequency = 1000uL;
			CounterIsSupported = false;
		}
		else
		{
			CounterIsSupported = true;
		}
		frequencyInNanoseconds = (double)frequency / 1000000000.0;
	}

	public HighResolutionTimer()
		: this(autoStart: false)
	{
	}

	public HighResolutionTimer(bool autoStart)
	{
		if (autoStart)
		{
			Start();
		}
	}

	public void Start()
	{
		startingValue = CurrentValue;
	}

	public void Pause()
	{
		ticksWhilePreviouslyRunning += startingValue;
		startingValue = 0uL;
	}

	public void Reset()
	{
		ticksWhilePreviouslyRunning = 0uL;
		startingValue = 0uL;
	}
}
