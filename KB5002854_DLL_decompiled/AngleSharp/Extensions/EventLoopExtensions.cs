using System;

namespace AngleSharp.Extensions;

internal static class EventLoopExtensions
{
	public static void Enqueue(this IEventLoop loop, Action action, TaskPriority priority = TaskPriority.Normal)
	{
		loop.Enqueue(delegate
		{
			action();
		}, priority);
	}
}
