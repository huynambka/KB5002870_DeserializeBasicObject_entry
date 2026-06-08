using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200233D RID: 9021
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SaveAsDraftButton : SaveButton
	{
		// Token: 0x1700698D RID: 27021
		// (get) Token: 0x06016211 RID: 90641 RVA: 0x008779BC File Offset: 0x00875BBC
		protected override string DefaultTemplateName
		{
			get
			{
				return "SaveAsDraftButton";
			}
		}

		// Token: 0x1700698E RID: 27022
		// (get) Token: 0x06016212 RID: 90642 RVA: 0x008779C3 File Offset: 0x00875BC3
		// (set) Token: 0x06016213 RID: 90643 RVA: 0x008779CB File Offset: 0x00875BCB
		[Category("Behavior")]
		[DefaultValue("")]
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

		// Token: 0x06016214 RID: 90644 RVA: 0x008779F0 File Offset: 0x00875BF0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs args)
		{
			base.OnPreRender(args);
			if (this.Visible && !string.IsNullOrEmpty(this.RibbonCommand) && base.RenderContext.CurrentPageComponent != null && base.RenderContext.CurrentPageComponent is SPToolbarRibbonAdapter)
			{
				((SPListFormWebPartPageComponent)base.RenderContext.CurrentPageComponent).AddFormSubmitButton(this);
			}
		}

		// Token: 0x1700698F RID: 27023
		// (get) Token: 0x06016215 RID: 90645 RVA: 0x00877A4E File Offset: 0x00875C4E
		// (set) Token: 0x06016216 RID: 90646 RVA: 0x00877A8A File Offset: 0x00875C8A
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.List != null && base.List.EnableModeration && (!this.ListItem.HasPublishedVersion || !base.List.DoesUserHavePermissionsForUI(SPBasePermissions.ApproveItems)) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06016217 RID: 90647 RVA: 0x00877A93 File Offset: 0x00875C93
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			base.ButtonControl.ID = "diidIOSaveItemAsDraft";
		}

		// Token: 0x0400E34A RID: 58186
		private string m_command = "Ribbon.ListForm.Edit.Commit.SaveAsDraft";
	}
}
