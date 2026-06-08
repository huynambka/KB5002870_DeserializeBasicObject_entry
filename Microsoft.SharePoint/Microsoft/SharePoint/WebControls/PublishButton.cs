using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200233B RID: 9019
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class PublishButton : SaveButton
	{
		// Token: 0x1700698B RID: 27019
		// (get) Token: 0x06016208 RID: 90632 RVA: 0x008776F0 File Offset: 0x008758F0
		// (set) Token: 0x06016209 RID: 90633 RVA: 0x008776F8 File Offset: 0x008758F8
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.m_command = value;
				this.ViewState["RibbonCommand"] = value;
			}
		}

		// Token: 0x0601620A RID: 90634 RVA: 0x0087771C File Offset: 0x0087591C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs args)
		{
			base.OnPreRender(args);
			if (this.Visible && !string.IsNullOrEmpty(this.RibbonCommand) && base.RenderContext.CurrentPageComponent != null && base.RenderContext.CurrentPageComponent is SPToolbarRibbonAdapter)
			{
				((SPListFormWebPartPageComponent)base.RenderContext.CurrentPageComponent).AddFormSubmitButton(this);
			}
		}

		// Token: 0x1700698C RID: 27020
		// (get) Token: 0x0601620B RID: 90635 RVA: 0x0087777A File Offset: 0x0087597A
		// (set) Token: 0x0601620C RID: 90636 RVA: 0x008777A9 File Offset: 0x008759A9
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.List != null && (!base.List.EnableModeration || base.List.DoesUserHavePermissionsForUI(SPBasePermissions.ApproveItems)) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x0601620D RID: 90637 RVA: 0x008777B2 File Offset: 0x008759B2
		protected override bool SaveItem()
		{
			if (base.List.EnableModeration)
			{
				base.ItemContext.Item["_ModerationStatus"] = 0;
			}
			return base.SaveItem();
		}

		// Token: 0x0400E349 RID: 58185
		private string m_command = "Ribbon.ListForm.Edit.Commit.Publish";
	}
}
