using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class OperationsLandingPage : GlobalAdminPageBase
{
	protected FeatureLinkSections Sections;

	protected void OnAddLink(object sender, AddLinkEventArgs e)
	{
		HyperLink link = e.Link;
		if (link == null)
		{
			return;
		}
		switch (link.ID)
		{
		case "AdministrationRoles":
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			SPGroup val2 = contextWeb.Groups[SPConstants.FarmAdministratorsGroupId];
			if (val2 != null)
			{
				link.NavigateUrl = link.NavigateUrl + "?MembershipGroupId=" + ((SPMember)val2).ID;
			}
			break;
		}
		case "IncomingEmailServer":
		case "TopologyServices":
			link.Visible = base.GlobalAdmin.IsCurrentUserMachineAdmin();
			break;
		case "ApproveDGs":
			link.Visible = false;
			try
			{
				SPSite contextSite = SPControl.GetContextSite(Context);
				if (contextSite != null)
				{
					string localizedString = SPUtility.GetLocalizedString("$Resources:core,DistributionGroups_Title;", "core", contextSite.RootWeb.Language);
					SPListCollection lists = contextSite.RootWeb.Lists;
					SPList val = lists[localizedString];
					if (val != null)
					{
						link.NavigateUrl = val.DefaultViewUrl;
						link.Visible = true;
					}
				}
				break;
			}
			catch
			{
				break;
			}
		}
	}
}
