using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

[ActionBaseType(typeof(OsrvPrejoinedFarmAction))]
[Guid("6D61F5F5-67B8-40d1-9711-7AC38F6B76DE")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[TargetSchemaVersion("15.0.1.0")]
[TargetUpgradableObject(typeof(SPPrejoinedFarm))]
public sealed class OsrvPrejoinedFarmSequence : SPPersistedObjectSequence
{
	internal SPPrejoinedFarm PrejoinedFarm
	{
		get
		{
			object upgradableObject = ((SPSequence)this).UpgradableObject;
			return (SPPrejoinedFarm)((upgradableObject is SPPrejoinedFarm) ? upgradableObject : null);
		}
	}

	internal SPFarm Farm => PrejoinedFarm.Farm;
}
