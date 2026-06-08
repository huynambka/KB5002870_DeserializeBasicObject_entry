using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class CustomCSSResourceElement : ExternalHtmlResourceElement
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<link rel=\"stylesheet\" type=\"text/css\" ");
		HttpEncodingUtility.HtmlUrlAttributeEncode("href", ResourceFilePath.SharedStyleUrl("controls.css"), output);
		output.Write(">");
		SiteInfo siteInfo = SiteInfo.GetSiteInfo();
		base.ResourceFileUrl = siteInfo.PortalCSSUrl;
		if (base.ResourceFileUrl != null && base.ResourceFileUrl.Length > 0)
		{
			base.HtmlElement = HtmlElementType.StylesheetLink;
			base.Render(output);
		}
	}
}
