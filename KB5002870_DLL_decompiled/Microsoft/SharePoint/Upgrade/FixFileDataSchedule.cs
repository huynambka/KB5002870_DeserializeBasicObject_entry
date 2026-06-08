using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.9.0")]
internal class FixFileDataSchedule : SPWebApplicationAction
{
	public override string Description => "Adjust timer job schedule of file data cleanup job.";

	public override void Upgrade()
	{
		SPFileFragmentsTableCleanupJobDefinition value = base.WssWebApplication.JobDefinitions.GetValue<SPFileFragmentsTableCleanupJobDefinition>("job-filefragments-cleanup");
		if (value != null && value.Schedule.Equals(SPSchedule.FromString("weekly at sun 00:00:00")))
		{
			value.Schedule = SPSchedule.FromString("daily between 1:00:00 and 1:30:00");
			value.Update();
		}
	}
}
