using System;

namespace Microsoft.Office.Access.Services.BackgroundTasks;

internal interface ITaskSite
{
	IBackgroundTask Task { get; }

	DateTime NextRun { get; }

	void SetNextExecutionTime(TimeSpan span);

	void SetNextExecutionTime(DateTime time);
}
