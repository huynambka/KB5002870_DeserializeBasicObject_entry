using System;
using System.Diagnostics;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class ResourceConsumptionTracker
{
	private DateTime m_sessionStartTime;

	private DateTime m_LastUpdateTime;

	private TimeSpan m_lastCpuTime;

	private SessionId m_sessionId;

	private int m_threadId;

	internal void LogSessionStart(SessionId sessionId, int threadId)
	{
		m_sessionId = sessionId;
		m_threadId = threadId;
		m_sessionStartTime = DateTime.Now;
		m_LastUpdateTime = m_sessionStartTime;
		m_lastCpuTime = GetCurrentCPUUserProcessTime();
	}

	internal void LogSessionEnd(string appID, string currentUser, long memSnapshot)
	{
		DateTime now = DateTime.Now;
		TimeSpan currentCPUUserProcessTime = GetCurrentCPUUserProcessTime();
		LogInternal(appID, currentUser, now, currentCPUUserProcessTime, memSnapshot);
	}

	internal void LogSessionInterval(string appID, string currentUser, long memSnapshot)
	{
		DateTime now = DateTime.Now;
		TimeSpan currentCPUUserProcessTime = GetCurrentCPUUserProcessTime();
		LogInternal(appID, currentUser, now, currentCPUUserProcessTime, memSnapshot);
		m_LastUpdateTime = now;
		m_lastCpuTime = currentCPUUserProcessTime;
	}

	private void LogInternal(string appID, string currentUser, DateTime currTime, TimeSpan currCPU, long memSnapshot)
	{
		TimeSpan sessionDuration = new TimeSpan(currTime.Ticks - m_sessionStartTime.Ticks);
		TimeSpan timeSpan = new TimeSpan(currTime.Ticks - m_LastUpdateTime.Ticks);
		double num = 0.0;
		if (currCPU.Ticks > 0)
		{
			num = (double)(currCPU - m_lastCpuTime).Ticks / (double)timeSpan.Ticks * 100.0;
		}
		WriteUsageData(m_sessionId, appID, currentUser, sessionDuration, currCPU, memSnapshot, (int)num);
	}

	private TimeSpan GetCurrentCPUUserProcessTime()
	{
		foreach (ProcessThread thread in Process.GetCurrentProcess().Threads)
		{
			if (thread.Id == m_threadId)
			{
				return thread.UserProcessorTime;
			}
		}
		return default(TimeSpan);
	}

	private static void WriteUsageData(SessionId sessionId, string appId, string currentUser, TimeSpan sessionDuration, TimeSpan cpuTime, long currMemory, int currCpuUse)
	{
		ApplicationHost.SessionHost.AccessServicesResourceConsumptionProviderInstance?.WriteUsageData(sessionId.ToString(), appId, currentUser, sessionDuration.TotalMilliseconds, cpuTime.TotalMilliseconds, currMemory, currCpuUse);
	}
}
