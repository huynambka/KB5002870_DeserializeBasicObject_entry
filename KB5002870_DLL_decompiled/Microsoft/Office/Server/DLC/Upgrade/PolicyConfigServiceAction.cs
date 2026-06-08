using System;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.DLC.Upgrade;

internal abstract class PolicyConfigServiceAction : DlcFarmAction
{
	protected abstract string UpgradeActionName { get; }

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(2467483u, "ENTER -- {0}::Upgrade()", new object[1] { UpgradeActionName });
		PolicyConfigService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<PolicyConfigService>(PolicyConfigService.ServiceName);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			try
			{
				UpgradePolicyConfigService(value);
			}
			catch (Exception ex)
			{
				((SPAction)this).Log.ErrorTag(2467484u, "Failed to run {0}::Upgrade. Error:\n\n{1}", new object[2]
				{
					UpgradeActionName,
					ex.ToString()
				});
				throw;
			}
			((SPAction)this).Log.InfoTag(2467485u, "LEAVE -- {0}::Upgrade()", new object[1] { UpgradeActionName });
		}
		else
		{
			((SPAction)this).Log.WarningTag(2467486u, "Skipping upgrade action {0} because the PolicyConfigService was not found.", new object[1] { UpgradeActionName });
		}
		((SPAction)this).Log.InfoTag(2467487u, "LEAVE -- {0}::Upgrade()", new object[1] { UpgradeActionName });
	}

	protected abstract void UpgradePolicyConfigService(PolicyConfigService service);
}
