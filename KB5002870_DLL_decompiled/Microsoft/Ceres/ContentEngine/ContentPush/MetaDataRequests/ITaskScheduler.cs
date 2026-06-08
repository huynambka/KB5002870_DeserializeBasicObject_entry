using System;
using System.Threading;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MetaDataRequests;

internal interface ITaskScheduler
{
	CancellationToken Token { get; }

	bool RunActionInLoop(Action work, string name);
}
