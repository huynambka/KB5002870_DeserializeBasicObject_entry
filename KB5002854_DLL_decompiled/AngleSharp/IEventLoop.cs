using System;
using System.Threading;

namespace AngleSharp;

public interface IEventLoop
{
	IEventLoopEntry Enqueue(Action<CancellationToken> action, TaskPriority priority);

	void Spin();

	void Shutdown();
}
