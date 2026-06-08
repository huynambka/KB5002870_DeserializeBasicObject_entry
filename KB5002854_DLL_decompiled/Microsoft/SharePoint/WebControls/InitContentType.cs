using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class InitContentType : FormComponent
{
	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ItemContext.InSavePostBack)
			{
				return false;
			}
			if (base.ControlMode != SPControlMode.Display)
			{
				return false;
			}
			if (base.List == null || !base.List.ContentTypesEnabled || !base.Visible)
			{
				return false;
			}
			return true;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	public override bool ComponentRequiresPostback => false;

	protected override string DefaultTemplateName => "InitContentType";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter w)
	{
		if (Visible)
		{
			Label label = (Label)TemplateContainer.FindControl("InitContentType");
			label.Text = SPHttpUtility.HtmlEncode(base.ItemContext.ContentType.Name);
		}
		base.Render(w);
	}
}
