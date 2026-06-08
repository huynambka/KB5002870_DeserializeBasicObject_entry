using System;

namespace Microsoft.Office.CompliancePolicy.Dar;

public class TimeResourceUsage : ResourceUsage
{
	public override bool IsAvailableForEnqueue => true;

	protected override double GetTaskMeteringLevelChange(DarTask task)
	{
		if (((!DarTask.IsTaskFinalState(task.PreviousTaskState) && DarTask.IsTaskFinalState(task.TaskState)) || (task.PreviousTaskState == DarTaskState.Running && task.TaskState == DarTaskState.Ready)) && task.TaskLastExecutionStartTime != default(DateTime))
		{
			return task.TaskLastExecutionTime.Subtract(task.TaskLastExecutionStartTime).TotalMilliseconds;
		}
		return 0.0;
	}
}
