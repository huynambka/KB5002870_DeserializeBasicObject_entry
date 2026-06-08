using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.8.0")]
internal class FixFileDataSchedule2 : SPWebApplicationAction
{
	public override string Description => "Adjust timer job schedule of file data cleanup job.";

	public override void Upgrade()
	{
		SPFileFragmentsTableCleanupJobDefinition value = base.WssWebApplication.JobDefinitions.GetValue<SPFileFragmentsTableCleanupJobDefinition>("job-filefragments-cleanup");
		if (value != null)
		{
			value.FetchLimit = 1000L;
			value.Schedule = SPSchedule.FromString("every 15 minutes between 0 and 59");
			value.Update();
		}
	}
}
