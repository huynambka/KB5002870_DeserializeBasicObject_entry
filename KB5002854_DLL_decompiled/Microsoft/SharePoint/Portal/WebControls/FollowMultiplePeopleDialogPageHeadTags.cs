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
public class FollowMultiplePeopleDialogPageHeadTags : WebControl
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<meta ");
		HttpEncodingUtility.HtmlAttributeEncode("http-equiv", "content-type", output);
		HttpEncodingUtility.HtmlAttributeEncode("content", "text/html; charset=" + output.Encoding.HeaderName, output);
		output.Write(">");
		string text = StringResourceManager.GetString((LocStringId)4287);
		output.Write("<title>");
		SPHttpUtility.HtmlEncode(text, (TextWriter)output);
		output.Write("</title>");
	}
}
