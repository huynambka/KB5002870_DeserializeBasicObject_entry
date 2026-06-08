using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.17.0")]
internal class EnableIdentityColumnMaintenanceJob : SPWebApplicationAction
{
	public override string Description => "Enable SPIdentityColumnMaintenanceJobDefinition timer job.";

	public override void Upgrade()
	{
		SPIdentityColumnMaintenanceJobDefinition value = base.WssWebApplication.JobDefinitions.GetValue<SPIdentityColumnMaintenanceJobDefinition>("job-identity-column-maintenance");
		if (value == null)
		{
			value = new SPIdentityColumnMaintenanceJobDefinition("job-identity-column-maintenance", base.WssWebApplication);
			value.Schedule = SPSchedule.FromString("weekly at sat 05:00:00");
			value.Update();
		}
	}
}
