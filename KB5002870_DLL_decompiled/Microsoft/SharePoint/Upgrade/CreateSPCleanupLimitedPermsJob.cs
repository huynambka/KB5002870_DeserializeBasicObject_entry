using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.27.0")]
internal class CreateSPCleanupLimitedPermsJob : SPWebApplicationAction
{
	public override string Description => "Create SPCleanupLimitedPerms timer job.";

	public override void Upgrade()
	{
		SPCleanupLimitedPermsJobDefinition sPCleanupLimitedPermsJobDefinition = base.WssWebApplication.JobDefinitions.GetValue<SPCleanupLimitedPermsJobDefinition>("job-cleanup-limited-perms");
		if (sPCleanupLimitedPermsJobDefinition == null)
		{
			sPCleanupLimitedPermsJobDefinition = new SPCleanupLimitedPermsJobDefinition("job-cleanup-limited-perms", base.WssWebApplication);
		}
		sPCleanupLimitedPermsJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
		sPCleanupLimitedPermsJobDefinition.FetchLimit = 5000L;
		sPCleanupLimitedPermsJobDefinition.Update();
	}
}
