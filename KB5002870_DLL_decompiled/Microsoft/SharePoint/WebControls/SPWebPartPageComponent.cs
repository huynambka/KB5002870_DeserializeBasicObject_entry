using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPWebPartPageComponent : SPToolbarRibbonAdapter
{
	private WebPart m_webPart;

	internal WebPart WebPart => m_webPart;

	public SPWebPartPageComponent(string id, WebPart webPart)
		: base(id)
	{
		m_webPart = webPart;
	}

	protected override void RenderPageComponentScript(HtmlTextWriter output, string toolbarDataName)
	{
		output.Write("SP.Ribbon.PageManager.get_instance().addPageComponent(new SP.Ribbon.WebPartPageComponent(");
		output.Write("'");
		output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(Id));
		output.Write("',");
		output.Write(toolbarDataName);
		output.Write("));");
		output.Write("\n}\n");
	}
}
