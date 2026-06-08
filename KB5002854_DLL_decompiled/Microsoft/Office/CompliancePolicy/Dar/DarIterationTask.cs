using System;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.ComplianceTask;

namespace Microsoft.Office.CompliancePolicy.Dar;

public class DarIterationTask : ComplianceTask<DarIterationTask.DarIterationData>
{
	public class DarIterationData : ComplianceTaskData
	{
		public int StartPage { get; set; }

		public int ExecutedPage { get; set; }

		public int Count { get; set; }

		public string FailReason { get; set; }
	}

	public override string TaskType => "Common.Iteration";

	public DarIterationTask()
	{
		base.TaskData = new DarIterationData();
	}

	public override DarTaskExecutionResult Execute(DarTaskManager darTaskManager)
	{
		if (base.TaskData.Scope == null)
		{
			base.TaskData.FailReason = "Iteration scope is undefined";
			darTaskManager.ExecutionLog.LogError("DarIterator", base.TenantId, CorrelationId, new InvalidOperationException("Iteration task is scheduled for running, but iterating scope has not been specified"), null);
			return DarTaskExecutionResult.Failed;
		}
		DarIterator darIterator = DarIterator.Get(base.TaskData.Scope, base.TenantId, ComplianceServiceProvider);
		return darIterator.RunOnNextPage(this, darTaskManager);
	}

	public override void CompleteTask(DarTaskManager darTaskManager)
	{
	}

	public virtual void ProcessCurrent(ComplianceItem complianceItem)
	{
		base.TaskData.Count++;
	}
}
