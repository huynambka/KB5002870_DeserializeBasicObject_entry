using System;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.Dar;

namespace Microsoft.Office.CompliancePolicy.ComplianceTask;

public abstract class PeriodicPolicyTask : ComplianceTask<ComplianceTaskData>
{
	private const int DefaultRetryCount = 20;

	private const int DefaultRetryIntervalInSeconds = 300;

	private int maxLevel = int.MaxValue;

	public virtual int MaxLevel
	{
		get
		{
			return maxLevel;
		}
		set
		{
			maxLevel = value;
		}
	}

	public PeriodicPolicyTask()
	{
		Category = DarTaskCategory.Medium;
		base.TaskRetryTotalCount = 20;
		base.TaskRetryInterval = new TimeSpan(0, 0, 300);
	}

	public override void CompleteTask(DarTaskManager darTaskManager)
	{
	}

	public override DarTaskExecutionResult Execute(DarTaskManager darTaskManager)
	{
		DarTaskAggregate darTaskAggregate = darTaskManager.ServiceProvider.DarTaskAggregateProvider.Find(base.TenantId, TaskType);
		ComplianceItemContainer complianceItemContainer = ComplianceServiceProvider.GetComplianceItemContainer(base.TenantId, (base.TaskData != null) ? base.TaskData.Scope : null);
		ComplianceService complianceService = new ComplianceService(this, darTaskManager);
		return complianceService.ApplyPeriodicPolicies(complianceItemContainer, darTaskAggregate.RetentionPeriod);
	}
}
