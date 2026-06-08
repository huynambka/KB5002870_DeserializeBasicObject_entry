using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class QuickLinksDialogPageHeadTags : WebControl
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<meta ");
		HttpEncodingUtility.HtmlAttributeEncode("http-equiv", "content-type", output);
		HttpEncodingUtility.HtmlAttributeEncode("content", "text/html; charset=" + output.Encoding.HeaderName, output);
		output.Write(">");
		string text = SPRequestParameterUtility.GetValue<string>(Page.Request, "Mode");
		if (string.IsNullOrEmpty(text))
		{
			text = "Link";
		}
		string text2 = StringResourceManager.GetString((LocStringId)(text.Equals("Link", StringComparison.OrdinalIgnoreCase) ? 4369 : 4286));
		output.Write("<title>");
		SPHttpUtility.HtmlEncode(text2, (TextWriter)output);
		output.Write("</title>");
	}
}
