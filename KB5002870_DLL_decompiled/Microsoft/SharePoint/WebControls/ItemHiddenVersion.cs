using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ItemHiddenVersion : FormComponent
{
	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.ItemContext.InSavePostBack || (ListItem != null && ListItem.HasExternalDataSource))
			{
				return false;
			}
			if (base.ControlMode == SPControlMode.Edit)
			{
				return true;
			}
			return base.Visible;
		}
	}

	public override bool ComponentRequiresPostback => false;

	protected override string DefaultTemplateName => "ItemHiddenVersion";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		base.OnLoad(e);
		if (base.ControlMode == SPControlMode.Edit && ListItem != null && !ListItem.HasExternalDataSource && Page.IsPostBack && !base.InDesign)
		{
			HtmlInputHidden htmlInputHidden = (HtmlInputHidden)TemplateContainer.FindControl("owshiddenversion");
			if (htmlInputHidden == null)
			{
				throw new ArgumentException("Corrupted ItemHiddenVersion template.");
			}
			if (!string.IsNullOrEmpty(htmlInputHidden.Value))
			{
				ListItem["owshiddenversion"] = htmlInputHidden.Value;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (base.ControlMode == SPControlMode.Edit && ListItem != null && !ListItem.HasExternalDataSource)
		{
			HtmlInputHidden htmlInputHidden = (HtmlInputHidden)TemplateContainer.FindControl("owshiddenversion");
			if (htmlInputHidden == null)
			{
				throw new ArgumentException("Corrupted ItemHiddenVersion template.");
			}
			htmlInputHidden.Value = ((!(ListItem["owshiddenversion"] is int)) ? Convert.ToInt32(ListItem["owshiddenversion"], CultureInfo.InvariantCulture) : ((int)ListItem["owshiddenversion"])).ToString(CultureInfo.InvariantCulture);
		}
	}
}
