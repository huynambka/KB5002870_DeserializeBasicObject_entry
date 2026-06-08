using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPWebServiceAction : SPAction
{
	public SPWebService WebService => base.UpgradableObject as SPWebService;

	public override void Commit()
	{
	}

	public override void Rollback()
	{
	}
}
