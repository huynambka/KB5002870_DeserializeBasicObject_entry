using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class BrokenLinksCheckerButton : SPLinkButton
{
	private string GetHrefString()
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		string empty = string.Empty;
		if (contextWeb.IsRootWeb)
		{
			return contextWeb.Site.Url + "/_layouts/LinksCheckerWiz.aspx";
		}
		return contextWeb.Url + "/_layouts/LinksCheckerWiz.aspx";
	}

	protected override void OnPreRender(EventArgs e)
	{
		((SPLinkButton)this).NavigateUrl = GetHrefString();
		((SPLinkButton)this).Text = StringResourceManager.GetString((LocStringId)6587);
		((SPLinkButton)this).OnPreRender(e);
	}
}
