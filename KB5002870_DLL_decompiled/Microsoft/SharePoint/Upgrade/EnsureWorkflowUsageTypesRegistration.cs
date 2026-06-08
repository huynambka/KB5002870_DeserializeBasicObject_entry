using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.14.0")]
internal sealed class EnsureWorkflowUsageTypesRegistration : SPFarmAction
{
	public override string Description => "Registers the usage types for workflow telemetry";

	public override void Upgrade()
	{
		SPWorkflowTimerService.Ensure();
	}
}
