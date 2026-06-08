using Microsoft.SharePoint;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.InfoPath.Server.Upgrade;

internal abstract class SiteAction : SPAction
{
	internal const string WSSv3Start = "12.0.0.0";

	internal const string WSSv3RTM = "12.0.0.5000";

	protected SPSite Site
	{
		get
		{
			object upgradableObject = ((SPAction)this).UpgradableObject;
			return (SPSite)((upgradableObject is SPSite) ? upgradableObject : null);
		}
	}

	public override void Commit()
	{
	}

	public override void Rollback()
	{
	}
}
