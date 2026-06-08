using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002350 RID: 9040
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ClaimReleaseTaskButton : FormButton
	{
		// Token: 0x170069AE RID: 27054
		// (get) Token: 0x06016274 RID: 90740 RVA: 0x0087AB60 File Offset: 0x00878D60
		private ClaimReleaseTaskButton.CRButtonMode ButtonMode
		{
			get
			{
				object obj = this.ViewState["CRButtonMode"];
				if (obj == null)
				{
					ClaimReleaseTaskButton.CRButtonMode mode = this.GetMode(this.ControlMode, base.List, base.ListItem, base.Web.CurrentUser);
					this.ViewState["CRButtonMode"] = mode;
					return mode;
				}
				return (ClaimReleaseTaskButton.CRButtonMode)obj;
			}
		}

		// Token: 0x170069AF RID: 27055
		// (get) Token: 0x06016275 RID: 90741 RVA: 0x0087ABC3 File Offset: 0x00878DC3
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x06016276 RID: 90742 RVA: 0x0087ABCC File Offset: 0x00878DCC
		[Conditional("DEBUG")]
		internal static void AssertNotMultiValueField(SPField field)
		{
			if (field == null)
			{
				return;
			}
			SPFieldLookup spfieldLookup = field as SPFieldLookup;
		}

		// Token: 0x06016277 RID: 90743 RVA: 0x0087ABE8 File Offset: 0x00878DE8
		private bool IsTaskAssignedToMyGroup(SPListItem li)
		{
			try
			{
				string text = (string)li["TaskGroup"];
				if (text == (string)li["AssignedTo"] && !string.IsNullOrEmpty(text))
				{
					SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(text);
					return base.Web.Request.IsCurrentUserMemberOfGroup(spfieldLookupValue.LookupId);
				}
			}
			catch (SPException)
			{
			}
			return false;
		}

		// Token: 0x06016278 RID: 90744 RVA: 0x0087AC60 File Offset: 0x00878E60
		private ClaimReleaseTaskButton.CRButtonMode GetMode(SPControlMode mode, SPList l, SPListItem li, SPUser user)
		{
			if (mode != SPControlMode.Display && mode != SPControlMode.Edit)
			{
				return ClaimReleaseTaskButton.CRButtonMode.Hidden;
			}
			if (l.BaseTemplate != SPListTemplateType.Tasks)
			{
				return ClaimReleaseTaskButton.CRButtonMode.Hidden;
			}
			if (li == null || li.IsNew)
			{
				return ClaimReleaseTaskButton.CRButtonMode.Hidden;
			}
			if (!li.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems))
			{
				return ClaimReleaseTaskButton.CRButtonMode.Hidden;
			}
			SPFieldBoolean spfieldBoolean = li.Fields.GetFieldById(SPBuiltInFieldId.Completed, false) as SPFieldBoolean;
			if (spfieldBoolean != null && li[SPBuiltInFieldId.Completed] != null && (bool)li[SPBuiltInFieldId.Completed])
			{
				return ClaimReleaseTaskButton.CRButtonMode.Hidden;
			}
			SPFieldLookup spfieldLookup = li.Fields.GetField("TaskGroup", false) as SPFieldLookup;
			if (spfieldLookup == null || spfieldLookup.AllowMultipleValues || li["TaskGroup"] == null)
			{
				return ClaimReleaseTaskButton.CRButtonMode.Hidden;
			}
			SPFieldLookup spfieldLookup2 = li.Fields.GetField("AssignedTo", false) as SPFieldLookup;
			if (spfieldLookup2 == null || spfieldLookup2.AllowMultipleValues)
			{
				return ClaimReleaseTaskButton.CRButtonMode.Hidden;
			}
			if (this.IsTaskAssignedToMyGroup(li))
			{
				return ClaimReleaseTaskButton.CRButtonMode.Claim;
			}
			SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue((string)li["AssignedTo"]);
			if (spfieldLookupValue.LookupId == user.ID)
			{
				return ClaimReleaseTaskButton.CRButtonMode.Release;
			}
			return ClaimReleaseTaskButton.CRButtonMode.Hidden;
		}

		// Token: 0x170069B0 RID: 27056
		// (get) Token: 0x06016279 RID: 90745 RVA: 0x0087AD5F File Offset: 0x00878F5F
		// (set) Token: 0x0601627A RID: 90746 RVA: 0x0087AD6D File Offset: 0x00878F6D
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.ButtonMode != ClaimReleaseTaskButton.CRButtonMode.Hidden;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x170069B1 RID: 27057
		// (get) Token: 0x0601627B RID: 90747 RVA: 0x0087AD76 File Offset: 0x00878F76
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIOClaimReleaseButton";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x0601627C RID: 90748 RVA: 0x0087AD8C File Offset: 0x00878F8C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					if (this.ButtonMode == ClaimReleaseTaskButton.CRButtonMode.Claim)
					{
						base.Text = SPHttpUtility.NoEncode(SPResource.GetString("GroupTaskAssignmentClaim", new object[0]));
						this.ToolTip = SPHttpUtility.NoEncode(SPResource.GetString("GroupTaskAssignmentClaimTooltip", new object[0]));
					}
					else if (this.ButtonMode == ClaimReleaseTaskButton.CRButtonMode.Release)
					{
						base.Text = SPHttpUtility.NoEncode(SPResource.GetString("GroupTaskAssignmentRelease", new object[0]));
						this.ToolTip = SPHttpUtility.NoEncode(SPResource.GetString("GroupTaskAssignmentReleaseTooltip", new object[0]));
					}
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					if (this.ButtonMode == ClaimReleaseTaskButton.CRButtonMode.Claim)
					{
						base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/gtaclaim.gif");
					}
					else
					{
						base.ImageUrl = SPHttpUtility.NoEncode("/" + SPUtility.ContextLayoutsFolder + "/images/gtarel.gif");
					}
				}
				base.PermissionContext = PermissionContext.CurrentItem;
				base.PermissionMode = PermissionMode.Any;
				if (base.Permissions == SPBasePermissions.EmptyMask)
				{
					base.Permissions = SPBasePermissions.EditListItems;
				}
			}
		}

		// Token: 0x0601627D RID: 90749 RVA: 0x0087AEAC File Offset: 0x008790AC
		protected override void OnClick(EventArgs e)
		{
			this.Page.Validate();
			if (this.Page.IsValid)
			{
				this.DoClaimOrRelease();
				SPUtility.Redirect(this.RedirectUrl, SPRedirectFlags.Default, this.Context);
			}
		}

		// Token: 0x0601627E RID: 90750 RVA: 0x0087AEE0 File Offset: 0x008790E0
		private void DoClaimOrRelease()
		{
			if (!this.Visible)
			{
				return;
			}
			SPListItem splistItem = base.Item as SPListItem;
			SPFieldUserValue spfieldUserValue = new SPFieldUserValue(base.Web, splistItem[SPBuiltInFieldId.AssignedTo].ToString());
			if (this.ButtonMode == ClaimReleaseTaskButton.CRButtonMode.Claim)
			{
				SPFieldUserValue spfieldUserValue2 = new SPFieldUserValue(base.Web, splistItem[SPBuiltInFieldId.TaskGroup].ToString());
				if (spfieldUserValue.LookupId != spfieldUserValue2.LookupId)
				{
					throw new SPException(SPResource.GetString("GroupTaskAssignmentClaimFailed", new object[0]));
				}
				splistItem[SPBuiltInFieldId.AssignedTo] = base.Web.CurrentUser;
			}
			else if (this.ButtonMode == ClaimReleaseTaskButton.CRButtonMode.Release)
			{
				if (spfieldUserValue.LookupId != base.Web.CurrentUser.ID)
				{
					throw new SPException(SPResource.GetString("GroupTaskAssignmentReleaseFailed", new object[0]));
				}
				splistItem[SPBuiltInFieldId.AssignedTo] = splistItem[SPBuiltInFieldId.TaskGroup];
			}
			object obj = splistItem[SPBuiltInFieldId.ContentTypeId];
			string text = obj as string;
			SPContentTypeId spcontentTypeId;
			if (text != null)
			{
				spcontentTypeId = new SPContentTypeId(text);
			}
			else
			{
				spcontentTypeId = (SPContentTypeId)obj;
			}
			if (spcontentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
			{
				SPWorkflowTask.AlterTask(splistItem, null, true);
				return;
			}
			splistItem.Update();
		}

		// Token: 0x0400E35A RID: 58202
		private string m_command = "Ribbon.ListForm.Display.Manage.ClaimReleaseTask";

		// Token: 0x02002351 RID: 9041
		private enum CRButtonMode
		{
			// Token: 0x0400E35C RID: 58204
			Claim,
			// Token: 0x0400E35D RID: 58205
			Release,
			// Token: 0x0400E35E RID: 58206
			Hidden,
			// Token: 0x0400E35F RID: 58207
			Uninitialized
		}
	}
}
