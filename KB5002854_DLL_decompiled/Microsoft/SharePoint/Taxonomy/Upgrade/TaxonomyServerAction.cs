using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

internal abstract class TaxonomyServerAction : SPAction
{
	protected SPServer Server
	{
		get
		{
			object upgradableObject = ((SPAction)this).UpgradableObject;
			return (SPServer)((upgradableObject is SPServer) ? upgradableObject : null);
		}
	}

	public override void Commit()
	{
	}

	public override void Rollback()
	{
	}
}
