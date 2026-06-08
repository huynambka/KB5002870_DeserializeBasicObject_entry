using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.DLC.Upgrade;

[ActionBaseType(typeof(DlcFarmAction))]
[Guid("6371575D-8EAE-41dd-903F-B9FBC2DA7AAD")]
[TargetSchemaVersion("15.0.1.0")]
[TargetUpgradableObject(typeof(SPFarm))]
internal class DlcFarmSequence : SPPersistedObjectSequence
{
	internal SPFarm Farm => (SPFarm)((SPSequence)this).UpgradableObject;
}
