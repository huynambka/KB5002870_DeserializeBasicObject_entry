using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.26.1")]
internal sealed class UpdateNumberOfDaysToSaveObjects : SPFarmAction
{
	public override string Description => "Update SPUpgradeSessionCleanupJobDefinition: NumberOfDaysToSaveObjects from 14 to 120.";

	public override void Upgrade()
	{
		SPFarm farm = base.Farm;
		if (farm == null)
		{
			throw new SPUpgradeException("Farm is null.");
		}
		SPTimerService timerService = farm.TimerService;
		if (timerService != null)
		{
			SPUpgradeSessionCleanupJobDefinition sPUpgradeSessionCleanupJobDefinition = timerService.JobDefinitions.GetValue(typeof(SPUpgradeSessionCleanupJobDefinition), "job-upgrade-upgradesession-cleanup") as SPUpgradeSessionCleanupJobDefinition;
			if (sPUpgradeSessionCleanupJobDefinition != null && sPUpgradeSessionCleanupJobDefinition.NumberOfDaysToSaveObjects == 14)
			{
				sPUpgradeSessionCleanupJobDefinition.NumberOfDaysToSaveObjects = 120;
				sPUpgradeSessionCleanupJobDefinition.Update();
			}
		}
	}
}
