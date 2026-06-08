using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.MobileControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MobilePersonalSpaceMainHeading : SPMobileLabel
{
	protected override void OnPreRender(EventArgs e)
	{
		string webTitle = ((SPPersonPage)(object)((Control)(object)this).Page).WebTitle;
		if (webTitle == null)
		{
			((TextControl)this).Text = StringResourceManager.GetString((LocStringId)4439);
		}
		else
		{
			((TextControl)this).Text = webTitle;
		}
	}
}
