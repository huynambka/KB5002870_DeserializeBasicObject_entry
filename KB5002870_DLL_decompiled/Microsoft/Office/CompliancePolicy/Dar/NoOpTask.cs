using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Microsoft.Office.CompliancePolicy.Dar;

public class NoOpTask : DarTask<NoOpTaskData>
{
	public override string TaskType => "Common.NoOp";

	public NoOpTask()
	{
		base.TaskData = new NoOpTaskData
		{
			States = new List<DarTaskExecutionResult>(1) { DarTaskExecutionResult.Completed },
			StateHistory = new List<DarTaskState>(4),
			SimulatedDelay = TimeSpan.FromSeconds(1.0)
		};
	}

	public override DarTaskExecutionResult Execute(DarTaskManager darTaskManager)
	{
		darTaskManager.ExecutionLog.LogInformation("NoOpTask", base.TenantId, CorrelationId, $"NoOp Task Executed Id:{base.Id}, Category:{Category}, Priority:{base.Priority}, Time:{DateTime.UtcNow}");
		DarTaskExecutionResult darTaskExecutionResult = base.TaskData.States.First();
		Thread.Sleep((int)base.TaskData.SimulatedDelay.TotalMilliseconds);
		base.TaskData.States = base.TaskData.States.Skip(1).ToList();
		darTaskManager.ExecutionLog.LogInformation("NoOpTask", base.TenantId, CorrelationId, $"NoOp Task Completed Id:{base.Id}, Category:{Category}, Priority:{base.Priority}, Time:{DateTime.UtcNow}, Result:{darTaskExecutionResult}");
		return darTaskExecutionResult;
	}

	public override void CompleteTask(DarTaskManager darTaskManager)
	{
	}

	protected override void OnExecuted(DarTaskState executionState)
	{
		base.TaskData.StateHistory.Add(executionState);
	}
}
