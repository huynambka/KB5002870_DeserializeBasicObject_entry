using Microsoft.SharePoint;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

internal abstract class SiteAction : SPAction
{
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
