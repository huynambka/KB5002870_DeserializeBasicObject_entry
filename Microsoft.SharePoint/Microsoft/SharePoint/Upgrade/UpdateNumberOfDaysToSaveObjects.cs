using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031E0 RID: 12768
	[TargetSchemaVersion("16.0.26.1")]
	internal sealed class UpdateNumberOfDaysToSaveObjects : SPFarmAction
	{
		// Token: 0x17009D5A RID: 40282
		// (get) Token: 0x0601E75F RID: 124767 RVA: 0x00A7D698 File Offset: 0x00A7B898
		public override string Description
		{
			get
			{
				return "Update SPUpgradeSessionCleanupJobDefinition: NumberOfDaysToSaveObjects from 14 to 120.";
			}
		}

		// Token: 0x0601E760 RID: 124768 RVA: 0x00A7D6A0 File Offset: 0x00A7B8A0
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
				SPUpgradeSessionCleanupJobDefinition spupgradeSessionCleanupJobDefinition = timerService.JobDefinitions.GetValue(typeof(SPUpgradeSessionCleanupJobDefinition), "job-upgrade-upgradesession-cleanup") as SPUpgradeSessionCleanupJobDefinition;
				if (spupgradeSessionCleanupJobDefinition != null && spupgradeSessionCleanupJobDefinition.NumberOfDaysToSaveObjects == 14)
				{
					spupgradeSessionCleanupJobDefinition.NumberOfDaysToSaveObjects = 120;
					spupgradeSessionCleanupJobDefinition.Update();
				}
			}
		}
	}
}
