using System;
using System.Collections.Generic;
using Microsoft.Office.CompliancePolicy.ComplianceTask;

namespace Microsoft.Office.CompliancePolicy.Dar;

public abstract class DarTaskFactory
{
	public virtual DarTask CreateTask(string taskType)
	{
		return taskType switch
		{
			"Common.NoOp" => new NoOpTask(), 
			"Common.Iteration" => new DarIterationTask(), 
			"Common.TaskGenerator" => new TaskGenerator(), 
			"Common.Retention" => new RetentionTask(), 
			_ => throw new InvalidOperationException("Unsupported TaskType"), 
		};
	}

	public IEnumerable<string> GetAllTaskTypes()
	{
		yield return "Common.BindingApplication";
		yield return "Common.NoOp";
		yield return "Common.Iteration";
		yield return "Common.Retention";
		yield return "Common.TaskGenerator";
		foreach (string workloadSpecificTaskType in GetWorkloadSpecificTaskTypes())
		{
			yield return workloadSpecificTaskType;
		}
	}

	protected virtual IEnumerable<string> GetWorkloadSpecificTaskTypes()
	{
		yield break;
	}
}
