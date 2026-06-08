using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SocialDataBookmarkletControl : WebControl
{
	protected override void Render(HtmlTextWriter htw)
	{
		Uri uri = new Uri(SPAlternateUrl.ContextUri, "/_layouts/SocialDataFrame.aspx");
		string value = "window.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(uri.AbsoluteUri) + "?Url='+encodeURIComponent(window.parent.location.href),'','height=360px,width=650px,scrollbars=1');";
		htw.Write(value);
	}
}
