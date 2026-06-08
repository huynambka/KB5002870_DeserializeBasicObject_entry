using System;
using Microsoft.Office.CompliancePolicy.Dar;

namespace Microsoft.Office.CompliancePolicy.ComplianceTask;

public class RetentionTask : PeriodicPolicyTask
{
	private const int DefaultRetryCount = 20;

	private const int DefaultRetryIntervalInSeconds = 300;

	public override string TaskType => "Common.Retention";

	public override TimeSpan DefaultMaxRunningTimeThreshold => TimeSpan.FromHours(8.0);

	public RetentionTask()
	{
		Category = DarTaskCategory.Medium;
		base.TaskRetryTotalCount = 20;
		base.TaskRetryInterval = new TimeSpan(0, 0, 300);
	}
}
