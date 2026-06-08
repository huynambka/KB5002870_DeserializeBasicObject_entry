using System;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.ComplianceTask;

internal static class BindingTaskWorkloadDataManager
{
	public static DarTaskExecutionResult UpdateWorkloadData(BindingTask task, DarTaskExecutionResult taskResult, TimeSpan retryInterval)
	{
		ArgumentValidator.ThrowIfNull("task", task);
		if (!task.BindingScenario.HasValue)
		{
			return taskResult;
		}
		PolicyScenario value = task.BindingScenario.Value;
		if (value == PolicyScenario.Dlp && task.IsQueryBasedBindingUnApplicationScenario())
		{
			DarTaskExecutionResult darTaskExecutionResult = taskResult;
			DlpBindingTaskWorkloadData dlpBindingTaskWorkloadData = new DlpBindingTaskWorkloadData(task.WorkloadData);
			task.WorkloadData = dlpBindingTaskWorkloadData.GetUpdatedWorkloadData(ref taskResult);
			if (darTaskExecutionResult != DarTaskExecutionResult.Yielded && taskResult == DarTaskExecutionResult.Yielded)
			{
				task.MinTaskScheduleTime += retryInterval;
			}
			return taskResult;
		}
		return taskResult;
	}

	public static bool IsBindingTaskRetriable(BindingTask task)
	{
		ArgumentValidator.ThrowIfNull("task", task);
		if (!task.BindingScenario.HasValue)
		{
			return false;
		}
		PolicyScenario value = task.BindingScenario.Value;
		if (value == PolicyScenario.Dlp && task.IsQueryBasedBindingUnApplicationScenario())
		{
			DlpBindingTaskWorkloadData dlpBindingTaskWorkloadData = new DlpBindingTaskWorkloadData(task.WorkloadData);
			return dlpBindingTaskWorkloadData.IsBindingTaskRetriable();
		}
		return false;
	}
}
