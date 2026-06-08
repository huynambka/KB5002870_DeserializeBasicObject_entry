using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AttachmentButton : FormButton
{
	private string m_command = "Ribbon.ListForm.Edit.Actions.AttachFile";

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (base.List == null || !base.List.EnableAttachments || base.List.BaseType == SPBaseType.Survey || (SPUtility.IsCompatibilityLevel15Up && base.List.BaseTemplate == SPListTemplateType.DiscussionBoard) || base.ItemContext.FormContext.IsNonDiscussionFolder)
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

	public override string RibbonCommand
	{
		get
		{
			return m_command;
		}
		set
		{
			m_command = value;
		}
	}

	public override string ButtonID
	{
		get
		{
			if (base.ButtonID == null)
			{
				return "diidIOAttach";
			}
			return base.ButtonID;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Visible)
		{
			return;
		}
		if (string.IsNullOrEmpty(base.Text))
		{
			base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextAttachFile"));
		}
		if (string.IsNullOrEmpty(base.ImageUrl))
		{
			base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/attachtb.gif");
		}
		if (string.IsNullOrEmpty(AccessKey))
		{
			AccessKey = SPResource.GetString("ButtonTextAttachFileAK");
		}
		if (string.IsNullOrEmpty(base.NavigateUrl))
		{
			base.NavigateUrl = "javascript:UploadAttachment()";
		}
		if (string.IsNullOrEmpty(base.OnClientClick))
		{
			base.OnClientClick = "javascript:UploadAttachment();";
		}
		if (base.Permissions == SPBasePermissions.EmptyMask)
		{
			if (ControlMode == SPControlMode.New)
			{
				base.PermissionContext = PermissionContext.CurrentFolder;
				base.Permissions = SPBasePermissions.AddListItems;
			}
			else if (ControlMode == SPControlMode.Edit)
			{
				base.PermissionContext = PermissionContext.CurrentItem;
				base.Permissions = SPBasePermissions.EditListItems;
			}
		}
	}
}
