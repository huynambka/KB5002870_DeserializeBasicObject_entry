using System;

namespace Microsoft.Office.Access.Server.BackgroundTasks;

internal interface ITaskSite
{
	IBackgroundTask Task { get; }

	DateTime NextRun { get; }

	void SetNextExecutionTime(TimeSpan span);

	void SetNextExecutionTime(DateTime time);
}
