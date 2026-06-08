using System;
using System.Threading;
using Microsoft.AnalysisServices.Streaming.Diagnostics;

namespace Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

internal class InitializationTask : BaseTask
{
	public static readonly TimeSpan AttemptInterval = TimeSpan.FromMinutes(5.0);

	private Guid serviceId;

	public override ScheduleInsertionPolicy InsertionPolicy => ScheduleInsertionPolicy.KeepFirstExcludeMemoryTasks;

	public InitializationTask(Server server, Guid serviceId)
		: this(server, serviceId, DateTime.UtcNow)
	{
	}

	public InitializationTask(Server server, Guid serviceId, DateTime scheduledExecutionTime)
		: base(server, scheduledExecutionTime)
	{
		this.serviceId = serviceId;
	}

	protected override void Run(CancellationToken ctx)
	{
		try
		{
			base.Server.Initialize(serviceId, ctx);
		}
		catch (Exception ex)
		{
			ServerPool.Diagnostics.LogMessage(TraceLevel.Medium, "SSPM: Initialization failed on server {0}: {1}", base.Server.Name, ex.ToString());
			DateTime dateTime = DateTime.UtcNow + AttemptInterval;
			BaseTask task = new InitializationTask(base.Server, serviceId, dateTime);
			ServerPool.TaskScheduler.Schedule(task, ctx);
		}
	}
}
