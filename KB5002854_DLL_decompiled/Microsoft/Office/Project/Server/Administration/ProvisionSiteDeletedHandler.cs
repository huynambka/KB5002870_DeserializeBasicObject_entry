using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.Administration;

public sealed class ProvisionSiteDeletedHandler : SPWebEventReceiver
{
	public override void SiteDeleted(SPWebEventProperties properties)
	{
	}
}
