using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.14.0")]
internal class EnableSPRecalculateThicketsJob : SPWebApplicationAction
{
	public override string Description => "Enable SPRecalculateThicketsJob timer job.";

	public override void Upgrade()
	{
		SPRecalculateThicketsJobDefinition sPRecalculateThicketsJobDefinition = base.WssWebApplication.JobDefinitions.GetValue<SPRecalculateThicketsJobDefinition>("job-recalc-thickets");
		if (sPRecalculateThicketsJobDefinition == null)
		{
			sPRecalculateThicketsJobDefinition = new SPRecalculateThicketsJobDefinition("job-recalc-thickets", base.WssWebApplication);
		}
		sPRecalculateThicketsJobDefinition.Schedule = SPSchedule.FromString("daily between 22:00:00 and 06:00:00");
		sPRecalculateThicketsJobDefinition.IsDisabled = false;
		sPRecalculateThicketsJobDefinition.FetchLimit = 25L;
		sPRecalculateThicketsJobDefinition.Update();
	}
}
