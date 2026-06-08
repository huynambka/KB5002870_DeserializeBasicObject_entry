using System;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class ThreadTimer
{
	private long m_userStartTime;

	private long m_kernelStartTime;

	private IntPtr m_startMeasurmentThreadHandle;

	internal ThreadTimer()
	{
	}

	internal void StartMeasurement()
	{
		m_startMeasurmentThreadHandle = SafeNativeMethods.GetCurrentThread();
		SafeNativeMethods.GetThreadTimes(m_startMeasurmentThreadHandle, out var _, out var _, out m_kernelStartTime, out m_userStartTime);
	}

	internal TimeSpan StopMeasurment()
	{
		IntPtr currentThread = SafeNativeMethods.GetCurrentThread();
		if (currentThread != m_startMeasurmentThreadHandle)
		{
			throw new InvalidOperationException("Thread timer start and stop used on different threads");
		}
		SafeNativeMethods.GetThreadTimes(m_startMeasurmentThreadHandle, out var _, out var _, out var lpKernelTime, out var lpUserTime);
		m_startMeasurmentThreadHandle = IntPtr.Zero;
		return TimeSpan.FromMilliseconds((lpKernelTime + lpUserTime - m_kernelStartTime - m_userStartTime) / 10000);
	}
}
