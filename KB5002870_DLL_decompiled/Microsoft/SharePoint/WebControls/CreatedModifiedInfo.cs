using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CreatedModifiedInfo : FormComponent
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
			if (base.ControlMode == SPControlMode.New)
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

	public override bool ComponentRequiresPostback => false;

	protected override string DefaultTemplateName
	{
		get
		{
			if (base.List == null || !base.List.EnableVersioning)
			{
				return "CreatedModifiedInfo";
			}
			return "CreatedModifiedVersionInfo";
		}
	}

	protected override string DefaultAlternateTemplateName => "CreatedVersionInfo";

	protected override ITemplate ControlTemplate
	{
		get
		{
			if (!base.ItemContext.IsCurrentItemVersion)
			{
				return base.AlternateTemplate;
			}
			return base.Template;
		}
	}
}
