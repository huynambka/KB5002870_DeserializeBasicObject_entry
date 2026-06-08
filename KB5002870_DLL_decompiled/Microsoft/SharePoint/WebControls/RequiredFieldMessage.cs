using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RequiredFieldMessage : FormComponent
{
	protected override string DefaultTemplateName => "RequiredFieldMessage";

	public override bool ComponentRequiresPostback => false;

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ControlMode == SPControlMode.Display)
			{
				return false;
			}
			if (base.ItemContext.InSavePostBack)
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
	protected override void OnPreRender(EventArgs e)
	{
		EnsureChildControls();
		bool visible = false;
		foreach (Control item in base.FieldControlCollection)
		{
			if (item.Visible && item is BaseFieldControl && ((BaseFieldControl)item).Field != null && ((BaseFieldControl)item).Field.Required)
			{
				visible = true;
				break;
			}
		}
		Visible = visible;
	}
}
