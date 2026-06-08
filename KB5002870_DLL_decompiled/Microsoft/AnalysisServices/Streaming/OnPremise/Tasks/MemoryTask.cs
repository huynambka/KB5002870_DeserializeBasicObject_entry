using System;
using System.Threading;

namespace Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

internal sealed class MemoryTask : BaseTask
{
	public static readonly TimeSpan TaskInterval = TimeSpan.FromMinutes(1.0);

	public override ScheduleInsertionPolicy InsertionPolicy => ScheduleInsertionPolicy.KeepFirst;

	public MemoryTask(Server server, DateTime executionTime)
		: base(server, executionTime)
	{
	}

	protected override void Run(CancellationToken ctx)
	{
		base.Server.UpdateMemory(ctx);
		BaseTask task = NextTask(base.Server);
		ServerPool.TaskScheduler.Schedule(task, ctx);
	}

	public static MemoryTask NextTask(Server server)
	{
		DateTime executionTime = DateTime.UtcNow + TaskInterval;
		return new MemoryTask(server, executionTime);
	}
}
