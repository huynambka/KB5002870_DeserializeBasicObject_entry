using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("0f2c6ec2-639a-478a-b8b7-1c79f1e73468")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:SearchBox")]
public class RightBodySectionSearchBox : SearchBoxEx
{
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		output.Write("<div class=\"ms-rightbodysectionsearchbox\" id=\"SBX\" ");
		HttpEncodingUtility.HtmlAttributeEncode("align", SiteInfo.GetRightAlignValue(), output);
		output.Write(">");
		((SearchBoxEx)this).RenderWebPart(output);
		output.Write("</div>");
	}
}
