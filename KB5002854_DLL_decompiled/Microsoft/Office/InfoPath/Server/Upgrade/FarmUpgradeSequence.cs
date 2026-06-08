using System.Runtime.InteropServices;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.InfoPath.Server.Upgrade;

[Guid("432086A8-CDC2-4482-9E65-38760C231C17")]
[TargetSchemaVersion("14.0.0.0")]
[TargetUpgradableObject(typeof(SPFarm))]
internal sealed class FarmUpgradeSequence : SPSequence
{
	public override void AddNextLevelObjects()
	{
		((SPSequence)this).AddNextLevelObjects();
		object upgradableObject = ((SPSequence)this).UpgradableObject;
		FormsService formsService = FormsService.TryGetService((SPFarm)((upgradableObject is SPFarm) ? upgradableObject : null));
		if ((SPPersistedObject)(object)formsService != (SPPersistedObject)null)
		{
			((SPDelegate)this).Log.Info(string.Concat("Adding FormsService Id=", ((SPPersistedObject)formsService).Id, " to the upgrade hierarchy."));
			((SPSequence)this).HierarchyManager.AddNextLevelObject(((SPSequence)this).UpgradableObject, (object)formsService);
		}
		else
		{
			((SPDelegate)this).Log.Info("No FormsService found to add to the hierarchy.");
		}
	}
}
