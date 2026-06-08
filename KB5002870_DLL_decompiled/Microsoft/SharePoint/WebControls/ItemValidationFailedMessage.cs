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
public sealed class ItemValidationFailedMessage : FormComponent
{
	public override bool ComponentRequiresPostback => false;

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ControlMode == SPControlMode.Display || base.ItemContext.FormContext.ItemValidationFailure == null)
			{
				return false;
			}
			return base.Visible;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		string valueToEncode = "";
		if (base.ItemContext.FormContext.ItemValidationFailure != null)
		{
			valueToEncode = base.ItemContext.FormContext.ItemValidationFailure.Message;
		}
		SPHttpUtility.NoEncode("<span class=\"ms-formvalidation\">", output);
		SPHttpUtility.HtmlEncode(valueToEncode, output);
		SPHttpUtility.NoEncode("</span>", output);
	}
}
