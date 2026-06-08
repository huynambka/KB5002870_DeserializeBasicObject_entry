using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.22.0")]
internal class CreateSPRepairThicketsJob : SPWebApplicationAction
{
	public override string Description => "Create SPRepairThicketsJob timer job.";

	public override void Upgrade()
	{
		SPRepairThicketsJobDefinition sPRepairThicketsJobDefinition = base.WssWebApplication.JobDefinitions.GetValue<SPRepairThicketsJobDefinition>("job-repair-thickets");
		if (sPRepairThicketsJobDefinition == null)
		{
			sPRepairThicketsJobDefinition = new SPRepairThicketsJobDefinition("job-repair-thickets", base.WssWebApplication);
		}
		sPRepairThicketsJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
		sPRepairThicketsJobDefinition.FetchLimit = 100000L;
		sPRepairThicketsJobDefinition.Update();
	}
}
