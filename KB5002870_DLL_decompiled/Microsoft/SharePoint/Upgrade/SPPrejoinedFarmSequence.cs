using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPPrejoinedFarmAction))]
[Guid("0D4B40AE-EC2E-405e-9254-4C8127D6A511")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[TargetSchemaVersion("15.0.1.0")]
[TargetUpgradableObject(typeof(SPPrejoinedFarm))]
public class SPPrejoinedFarmSequence : SPPersistedObjectSequence
{
	protected SPPrejoinedFarm PrejoinedFarm => base.UpgradableObject as SPPrejoinedFarm;

	protected SPFarm Farm => PrejoinedFarm.Farm;
}
