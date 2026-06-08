using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.Async;

internal sealed class SynchronizationContextTaskScheduler : TaskScheduler
{
	private readonly SynchronizationContext _synchronizationContext;

	internal SynchronizationContextTaskScheduler(SynchronizationContext context)
	{
		_synchronizationContext = context;
	}

	protected override void QueueTask(Task task)
	{
		_synchronizationContext.Post(PostCallback, task);
	}

	protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
	{
		if (SynchronizationContext.Current == _synchronizationContext)
		{
			return TryExecuteTask(task);
		}
		return false;
	}

	protected override IEnumerable<Task> GetScheduledTasks()
	{
		return null;
	}

	private void PostCallback(object obj)
	{
		TryExecuteTask((Task)obj);
	}
}
