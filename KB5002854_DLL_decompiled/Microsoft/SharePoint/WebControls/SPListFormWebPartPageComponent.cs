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
internal class SPListFormWebPartPageComponent : SPWebPartPageComponent
{
	public SPListFormWebPartPageComponent(string id, WebPart webPart)
		: base(id, webPart)
	{
	}

	protected override void Render(HtmlTextWriter output)
	{
		base.Render(output);
	}

	protected override void RenderPageComponentScript(HtmlTextWriter output, string toolbarDataName)
	{
		output.Write("\n");
		output.Write(toolbarDataName);
		output.Write("['ViewId']='");
		if (SPContext.Current != null && SPContext.Current.FormContext != null && SPContext.Current.FormContext.Form != null)
		{
			output.Write(SPContext.Current.FormContext.Form.ID.ToString());
		}
		output.Write("';\n");
		output.Write("var listFormPageComponent = new SP.Ribbon.ListFormWebPartPageComponent(");
		output.Write("'");
		output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(Id));
		output.Write("',");
		output.Write(toolbarDataName);
		output.Write(");");
		output.Write("\n");
		output.Write("SP.Ribbon.PageManager.get_instance().addPageComponent(listFormPageComponent");
		output.Write(");");
		output.Write("\n}\n");
	}
}
