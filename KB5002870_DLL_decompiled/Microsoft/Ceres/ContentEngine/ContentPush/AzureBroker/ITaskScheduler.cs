using System;
using System.Threading;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal interface ITaskScheduler
{
	CancellationToken Token { get; }

	bool RunActionInLoop(Action<object> work, string name, object parameterObject);

	bool RunActionInLoop(Action work, string name);

	bool RunActionInLoop(TaskWorker worker);

	void Stop();

	void WaitAll(TimeSpan timeout);

	bool IsDone();
}
