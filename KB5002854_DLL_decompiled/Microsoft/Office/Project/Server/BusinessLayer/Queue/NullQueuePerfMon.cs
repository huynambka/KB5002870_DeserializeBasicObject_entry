using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class NullQueuePerfMon : IQueuePerfMon, IDisposable
{
	public bool Enabled { get; set; }

	public void InitCounters()
	{
	}

	public void CloseCounters()
	{
	}

	public void UpdateCounters()
	{
	}

	public void QueueDepth(int depth, int newJobs)
	{
	}

	public void ActiveThreads(int activeThreads)
	{
	}

	public void JobComplete(QueueConstants.QueueMsgType msgType, QueueConstants.JobState jobState, bool jobWasRetried, TimeSpan waitTime, TimeSpan processTime)
	{
	}

	public void QueueSqlCall()
	{
	}

	public void QueueSqlRetry()
	{
	}

	public void Dispose()
	{
	}
}
