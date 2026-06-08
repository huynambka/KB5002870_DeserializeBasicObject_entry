using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SaveAsDraftButton : SaveButton
{
	private string m_command = "Ribbon.ListForm.Edit.Commit.SaveAsDraft";

	protected override string DefaultTemplateName => "SaveAsDraftButton";

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand
	{
		get
		{
			return m_command;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			m_command = value;
			ViewState["RibbonCommand"] = value;
		}
	}

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.List == null || !base.List.EnableModeration || (ListItem.HasPublishedVersion && base.List.DoesUserHavePermissionsForUI(SPBasePermissions.ApproveItems)))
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
	protected override void OnPreRender(EventArgs args)
	{
		base.OnPreRender(args);
		if (Visible && !string.IsNullOrEmpty(RibbonCommand) && base.RenderContext.CurrentPageComponent != null && base.RenderContext.CurrentPageComponent is SPToolbarRibbonAdapter)
		{
			((SPListFormWebPartPageComponent)base.RenderContext.CurrentPageComponent).AddFormSubmitButton(this);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		base.ButtonControl.ID = "diidIOSaveItemAsDraft";
	}
}
