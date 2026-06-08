using System;
using System.Threading;

namespace Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

internal class PingTask : BaseTask
{
	public static readonly TimeSpan StartingPingInterval = TimeSpan.FromSeconds(30.0);

	private long pingIntervalTicks;

	private TimeSpan PingInterval
	{
		get
		{
			long ticks = Thread.VolatileRead(ref pingIntervalTicks);
			return new TimeSpan(ticks);
		}
		set
		{
			long ticks = value.Ticks;
			Thread.VolatileWrite(ref pingIntervalTicks, ticks);
		}
	}

	public override ScheduleInsertionPolicy InsertionPolicy => ScheduleInsertionPolicy.KeepFirstExcludeMemoryTasks;

	public PingTask(Server server)
		: this(server, DateTime.UtcNow)
	{
	}

	public PingTask(Server server, DateTime pingTime)
		: this(server, pingTime, StartingPingInterval)
	{
	}

	private PingTask(Server server, DateTime pingTime, TimeSpan nextPingInterval)
		: base(server, pingTime)
	{
		PingInterval = nextPingInterval;
	}

	protected override void Run(CancellationToken ctx)
	{
		bool flag = false;
		try
		{
			base.Server.AssertServerConfiguration(ctx);
			flag = true;
		}
		catch (ConnectionException)
		{
		}
		catch (ServerConfigurationException)
		{
		}
		if (!flag)
		{
			DateTime pingTime = DateTime.UtcNow + PingInterval;
			TimeSpan timeSpan = PingInterval + PingInterval;
			if (timeSpan > TimeSpan.FromMinutes(10.0))
			{
				timeSpan = TimeSpan.FromMinutes(10.0);
			}
			BaseTask task = new PingTask(base.Server, pingTime, timeSpan);
			ServerPool.TaskScheduler.Schedule(task, ctx);
		}
		else
		{
			BaseTask task2 = MemoryTask.NextTask(base.Server);
			ServerPool.TaskScheduler.Schedule(task2, ctx);
		}
	}
}
