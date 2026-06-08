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
public class ShowWebUsageToolBarButton : ToolBarButton
{
	protected override string GetHrefString()
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		string empty = string.Empty;
		if (contextWeb.IsRootWeb)
		{
			return contextWeb.Site.Url + "/_layouts/SpUsageSite.aspx";
		}
		return contextWeb.Url + "/_layouts/SpUsageWeb.aspx";
	}

	protected override void OnPreRender(EventArgs e)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		Visible = ((SPSecurableObject)contextWeb).DoesUserHavePermissions((SPBasePermissions)2097152);
		base.OnPreRender(e);
	}
}
