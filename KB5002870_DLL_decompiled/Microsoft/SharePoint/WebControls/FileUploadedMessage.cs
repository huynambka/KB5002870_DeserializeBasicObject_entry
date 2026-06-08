using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class FileUploadedMessage : FormComponent
{
	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return base.ItemContext.FormContext.UploadMode;
		}
	}

	public override bool ComponentRequiresPostback => false;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (SPUtility.IsCheckedOut(base.ItemContext.Item))
		{
			output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("UploadMissingRequiredProperties")));
		}
		else if (base.List.BaseTemplate == SPListTemplateType.SolutionCatalog)
		{
			output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("UploadSolutionSucceeded")));
		}
		else
		{
			output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("UploadSucceeded")));
		}
	}
}
