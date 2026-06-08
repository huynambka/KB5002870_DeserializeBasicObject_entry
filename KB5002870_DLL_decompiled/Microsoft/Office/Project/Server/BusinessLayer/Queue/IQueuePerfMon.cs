using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal interface IQueuePerfMon : IDisposable
{
	bool Enabled { get; set; }

	void InitCounters();

	void CloseCounters();

	void UpdateCounters();

	void QueueDepth(int depth, int newJobs);

	void ActiveThreads(int activeThreads);

	void JobComplete(QueueConstants.QueueMsgType msgType, QueueConstants.JobState jobState, bool jobWasRetried, TimeSpan waitTime, TimeSpan processTime);

	void QueueSqlCall();

	void QueueSqlRetry();
}
