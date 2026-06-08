using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPPrejoinedFarmAction : SPAction
{
	protected SPPrejoinedFarm PrejoinedFarm => base.UpgradableObject as SPPrejoinedFarm;

	protected SPFarm Farm => PrejoinedFarm.Farm;

	public override void Commit()
	{
	}

	public override void Rollback()
	{
	}
}
