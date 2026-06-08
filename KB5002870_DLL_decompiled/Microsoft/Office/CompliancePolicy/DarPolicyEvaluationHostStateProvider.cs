using Microsoft.Office.CompliancePolicy.Dar;

namespace Microsoft.Office.CompliancePolicy;

public class DarPolicyEvaluationHostStateProvider : HostStateProvider
{
	internal DarTask DarTask { get; set; }

	internal DarTaskManager DarTaskManager { get; set; }

	public DarPolicyEvaluationHostStateProvider(DarTask darTask, DarTaskManager darTaskManager)
	{
		ArgumentValidator.ThrowIfNull("darTask", darTask);
		ArgumentValidator.ThrowIfNull("darTaskManager", darTaskManager);
		DarTask = darTask;
		DarTaskManager = darTaskManager;
	}

	public override bool IsShuttingDown()
	{
		return !DarTask.ShouldContinue(DarTaskManager);
	}
}
