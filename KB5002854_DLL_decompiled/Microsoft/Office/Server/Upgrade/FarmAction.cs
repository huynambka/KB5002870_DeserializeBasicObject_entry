using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

internal abstract class FarmAction : SPAction
{
	protected SPFarm Farm
	{
		get
		{
			object upgradableObject = ((SPAction)this).UpgradableObject;
			return (SPFarm)((upgradableObject is SPFarm) ? upgradableObject : null);
		}
	}

	public override void Rollback()
	{
	}

	public override void Commit()
	{
	}
}
