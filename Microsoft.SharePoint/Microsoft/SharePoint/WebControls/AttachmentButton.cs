using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002357 RID: 9047
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AttachmentButton : FormButton
	{
		// Token: 0x170069B6 RID: 27062
		// (get) Token: 0x06016294 RID: 90772 RVA: 0x0087BA38 File Offset: 0x00879C38
		// (set) Token: 0x06016295 RID: 90773 RVA: 0x0087BA98 File Offset: 0x00879C98
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.List != null && base.List.EnableAttachments && base.List.BaseType != SPBaseType.Survey && (!SPUtility.IsCompatibilityLevel15Up || base.List.BaseTemplate != SPListTemplateType.DiscussionBoard) && !base.ItemContext.FormContext.IsNonDiscussionFolder && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x170069B7 RID: 27063
		// (get) Token: 0x06016296 RID: 90774 RVA: 0x0087BAA1 File Offset: 0x00879CA1
		// (set) Token: 0x06016297 RID: 90775 RVA: 0x0087BAA9 File Offset: 0x00879CA9
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
			set
			{
				this.m_command = value;
			}
		}

		// Token: 0x170069B8 RID: 27064
		// (get) Token: 0x06016298 RID: 90776 RVA: 0x0087BAB2 File Offset: 0x00879CB2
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

		// Token: 0x06016299 RID: 90777 RVA: 0x0087BAC8 File Offset: 0x00879CC8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextAttachFile", new object[0]));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/attachtb.gif");
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("ButtonTextAttachFileAK", new object[0]);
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
					if (this.ControlMode == SPControlMode.New)
					{
						base.PermissionContext = PermissionContext.CurrentFolder;
						base.Permissions = SPBasePermissions.AddListItems;
						return;
					}
					if (this.ControlMode == SPControlMode.Edit)
					{
						base.PermissionContext = PermissionContext.CurrentItem;
						base.Permissions = SPBasePermissions.EditListItems;
					}
				}
			}
		}

		// Token: 0x0400E362 RID: 58210
		private string m_command = "Ribbon.ListForm.Edit.Actions.AttachFile";
	}
}
