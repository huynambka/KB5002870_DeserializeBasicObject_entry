using Microsoft.Office.CompliancePolicy.ComplianceTask;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.SharePoint.Internal;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Dar;

public class SPDarTaskFactory : DarTaskFactory
{
	private SPContentDatabase contentDatabase;

	public SPDarTaskFactory(SPContentDatabase contentDatabase)
	{
		this.contentDatabase = contentDatabase;
	}

	public override DarTask CreateTask(string taskType)
	{
		switch (taskType)
		{
		case "Common.BindingApplication":
		{
			SPBindingTask sPBindingTask = new SPBindingTask();
			sPBindingTask.Category = DarTaskCategory.Urgent;
			sPBindingTask.ComplianceServiceProvider = new SPComplianceServiceProvider(contentDatabase);
			return sPBindingTask;
		}
		case "Common.Retention":
		{
			RetentionTask retentionTask = new RetentionTask();
			retentionTask.Category = DarTaskCategory.Medium;
			retentionTask.ComplianceServiceProvider = new SPComplianceServiceProvider(contentDatabase);
			return retentionTask;
		}
		case "Common.DLPApplication":
		{
			SPDlpPeriodicPolicyTask sPDlpPeriodicPolicyTask = new SPDlpPeriodicPolicyTask();
			sPDlpPeriodicPolicyTask.Category = DarTaskCategory.High;
			sPDlpPeriodicPolicyTask.ComplianceServiceProvider = new SPComplianceServiceProvider(contentDatabase);
			return sPDlpPeriodicPolicyTask;
		}
		case "Common.TaskGenerator":
		{
			TaskGenerator taskGenerator = new TaskGenerator();
			taskGenerator.Category = DarTaskCategory.Urgent;
			taskGenerator.ComplianceServiceProvider = new SPComplianceServiceProvider(contentDatabase);
			return taskGenerator;
		}
		default:
			return base.CreateTask(taskType);
		}
	}

	public DarTaskAggregate CreateTaskAggregate(string taskType)
	{
		return new SPDarTaskAggregate();
	}
}
