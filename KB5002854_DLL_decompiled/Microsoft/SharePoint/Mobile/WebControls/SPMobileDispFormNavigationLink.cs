using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileDispFormNavigationLink : SPMobileDispFormNavigation
{
	protected override Control CreateLinkControl()
	{
		Control result = null;
		if (DisplayNavigation && !string.IsNullOrEmpty(Text))
		{
			if (!string.IsNullOrEmpty(Url))
			{
				SPMobileStripLink sPMobileStripLink = new SPMobileStripLink();
				sPMobileStripLink.Text = Text;
				sPMobileStripLink.NavigateUrl = Url;
				result = sPMobileStripLink;
			}
			else
			{
				Label label = new Label();
				label.Text = Text;
				result = label;
			}
		}
		return result;
	}
}
