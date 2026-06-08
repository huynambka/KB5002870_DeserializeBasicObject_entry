using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class OrganizationPublicWebPartPage : WebPartPage
{
	protected override void OnPreRender(EventArgs e)
	{
		((WebPartPage)this).OnPreRender(e);
		SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
		if (current != null)
		{
			((Ribbon)(object)current).CommandUIVisible = false;
		}
	}
}
