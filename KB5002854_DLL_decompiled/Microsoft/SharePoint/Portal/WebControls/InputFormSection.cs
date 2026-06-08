using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormSection : Control
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<tr");
		if (!string.IsNullOrEmpty(ID))
		{
			output.Write(" id=");
			output.Write(HttpEncodingUtility.HtmlAttributeEncode(ID + "_Seperator"));
		}
		output.Write("><td colspan='3' class=\"ms-sectionline\" height='1'><a name=\"" + ID + "\"></a><img alt=\"\"");
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", ResourceFilePath.SharedOrStsGlobalAdminImageUrl("empty.gif"), output);
		output.Write("/></td></tr><tr");
		if (!string.IsNullOrEmpty(ID))
		{
			output.Write(" id=");
			output.Write(HttpEncodingUtility.HtmlAttributeEncode(ID + "_Value"));
		}
		output.Write(">");
		base.Render(output);
		output.Write("</tr>");
	}
}
