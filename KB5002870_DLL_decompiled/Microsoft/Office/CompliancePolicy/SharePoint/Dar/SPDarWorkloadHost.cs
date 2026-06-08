using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Dar;

public class SPDarWorkloadHost : DarWorkloadHost
{
	private SPJobState jobState;

	public SPDarWorkloadHost(SPJobState jobState)
	{
		this.jobState = jobState;
	}

	public override DarTaskExecutionCommand ShouldContinue(DarTask task, out string additionalInformation)
	{
		additionalInformation = string.Empty;
		if (jobState != null && jobState.ShouldStop)
		{
			return DarTaskExecutionCommand.YieldTask;
		}
		return DarTaskExecutionCommand.ContinueExecution;
	}
}
