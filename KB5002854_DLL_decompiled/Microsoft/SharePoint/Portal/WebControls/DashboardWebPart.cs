using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DashboardWebPart : WebPart
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
		CssRegistration.Register(CommunitiesConstants.CommunitiesCssFile);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		((Control)(object)this).Controls.Clear();
		CommunityStats child = new CommunityStats();
		((Control)(object)this).Controls.Add((Control)(object)child);
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		((Control)(object)this).EnsureChildControls();
		((WebPart)this).RenderWebPart(output);
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}
}
