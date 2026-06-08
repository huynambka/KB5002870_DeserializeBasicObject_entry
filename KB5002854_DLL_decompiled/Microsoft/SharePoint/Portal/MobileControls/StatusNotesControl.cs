using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class StatusNotesControl : SPMobileLabel
{
	protected override void OnPreRender(EventArgs e)
	{
		((MobileControl)this).OnPreRender(e);
		UserProfile ownerProfile = IdentityControl.GetOwnerProfile(((Control)(object)this).Page, SPControl.GetContextWeb(HttpContext.Current));
		if (ownerProfile == null || ownerProfile["SPS-StatusNotes"].Value == null)
		{
			((Control)(object)this).Visible = false;
		}
		else
		{
			((TextControl)this).Text = SPMobileUtility.GetEllipsisString((string)ownerProfile["SPS-StatusNotes"].Value, 256);
		}
	}
}
