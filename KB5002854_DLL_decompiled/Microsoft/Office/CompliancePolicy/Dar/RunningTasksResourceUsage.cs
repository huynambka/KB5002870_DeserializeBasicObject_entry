namespace Microsoft.Office.CompliancePolicy.Dar;

public class RunningTasksResourceUsage : ResourceUsage
{
	public override bool IsAvailableForExecution => true;

	protected override double GetTaskMeteringLevelChange(DarTask task)
	{
		if (task.PreviousTaskState == DarTaskState.None && task.TaskState == DarTaskState.Ready)
		{
			return 1.0;
		}
		if (!DarTask.IsTaskFinalState(task.PreviousTaskState) && DarTask.IsTaskFinalState(task.TaskState))
		{
			return -1.0;
		}
		return 0.0;
	}
}
