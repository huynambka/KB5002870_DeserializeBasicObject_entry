using System;
using System.Web;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

public class ManageLinks : ProfileAdminPage
{
	protected ManageLinksControl manageLinksControl;

	protected StringValue PageHeader;

	protected StringValue PageTitle;

	protected StringValue PageDescription;

	protected override void OnLoad(EventArgs e)
	{
		switch ((linksType)(SPRequestParameterUtility.TryGetValue<int?>(HttpContext.Current.Request, "LinksType") ?? 2))
		{
		case linksType.PersonalSites:
			PageTitle.LocId = (LocStringId)7852;
			PageHeader.LocId = (LocStringId)7852;
			PageDescription.LocId = (LocStringId)7853;
			break;
		case linksType.Personalization:
			PageTitle.LocId = (LocStringId)7856;
			PageHeader.LocId = (LocStringId)7856;
			PageDescription.LocId = (LocStringId)7857;
			break;
		case linksType.Published:
			PageTitle.LocId = (LocStringId)7854;
			PageHeader.LocId = (LocStringId)7854;
			PageDescription.LocId = (LocStringId)7855;
			break;
		}
	}
}
