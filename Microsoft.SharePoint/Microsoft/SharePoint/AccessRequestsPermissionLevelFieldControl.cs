using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02002203 RID: 8707
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class AccessRequestsPermissionLevelFieldControl : BaseFieldControl
	{
		// Token: 0x170065AB RID: 26027
		// (get) Token: 0x06015629 RID: 87593 RVA: 0x0083A509 File Offset: 0x00838709
		private bool CanGrantPermission
		{
			get
			{
				return this.TargetWeb.HasUniqueRoleAssignments && this.TargetWeb.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
			}
		}

		// Token: 0x170065AC RID: 26028
		// (get) Token: 0x0601562A RID: 87594 RVA: 0x0083A52B File Offset: 0x0083872B
		protected override string DefaultTemplateName
		{
			get
			{
				if (base.ControlMode != SPControlMode.Display)
				{
					return "AccessRequestsPermissionLevelFieldControl";
				}
				return this.DisplayTemplateName;
			}
		}

		// Token: 0x170065AD RID: 26029
		// (get) Token: 0x0601562B RID: 87595 RVA: 0x0083A542 File Offset: 0x00838742
		// (set) Token: 0x0601562C RID: 87596 RVA: 0x0083A549 File Offset: 0x00838749
		public override string DisplayTemplateName
		{
			get
			{
				return "AccessRequestsPermissionLevelFieldControlForDisplay";
			}
			set
			{
				base.DisplayTemplateName = value;
			}
		}

		// Token: 0x170065AE RID: 26030
		// (get) Token: 0x0601562D RID: 87597 RVA: 0x0083A554 File Offset: 0x00838754
		private bool IsRoleDefinitionMode
		{
			get
			{
				if (!this.m_IsRoleDefinitionModeSet)
				{
					string text = (string)this.ListItem[SPAccessRequestsUtility.FieldIds.PermissionType];
					if (!string.IsNullOrEmpty(text))
					{
						this.m_IsRoleDefinitionMode = text.Equals("Role Definition");
						this.m_IsRoleDefinitionModeSet = true;
					}
				}
				return this.m_IsRoleDefinitionMode;
			}
		}

		// Token: 0x170065AF RID: 26031
		// (get) Token: 0x0601562E RID: 87598 RVA: 0x0083A5A5 File Offset: 0x008387A5
		private SPGroupCollection ReferencedGroups
		{
			get
			{
				if (this.m_referencedGroups == null)
				{
					this.m_referencedGroups = this.TargetWeb.RoleAssignments.Groups;
				}
				return this.m_referencedGroups;
			}
		}

		// Token: 0x170065B0 RID: 26032
		// (get) Token: 0x0601562F RID: 87599 RVA: 0x0083A5CB File Offset: 0x008387CB
		private SPRoleDefinitionCollection ReferencedRoleDefinitions
		{
			get
			{
				if (!this.m_referencedRoleDefinitionsSet)
				{
					this.m_referencedRoleDefinitions = (this.CanGrantPermission ? this.TargetWeb.RoleDefinitions : null);
					this.m_referencedRoleDefinitionsSet = true;
				}
				return this.m_referencedRoleDefinitions;
			}
		}

		// Token: 0x170065B1 RID: 26033
		// (get) Token: 0x06015630 RID: 87600 RVA: 0x0083A600 File Offset: 0x00838800
		private SPRoleAssignmentCollection TargetRoleAssignments
		{
			get
			{
				if (!this.m_TargetRoleAssignmentsSet)
				{
					this.m_TargetRoleAssignments = null;
					if (this.TargetWeb.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
					{
						this.m_TargetRoleAssignments = this.TargetWeb.RoleAssignments;
					}
					this.m_TargetRoleAssignmentsSet = true;
				}
				return this.m_TargetRoleAssignments;
			}
		}

		// Token: 0x170065B2 RID: 26034
		// (get) Token: 0x06015631 RID: 87601 RVA: 0x0083A650 File Offset: 0x00838850
		private SPWeb TargetWeb
		{
			get
			{
				return this.ListItem.Web;
			}
		}

		// Token: 0x170065B3 RID: 26035
		// (get) Token: 0x06015632 RID: 87602 RVA: 0x0083A65D File Offset: 0x0083885D
		// (set) Token: 0x06015633 RID: 87603 RVA: 0x0083A680 File Offset: 0x00838880
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				if (base.ControlMode == SPControlMode.Display)
				{
					return base.Value;
				}
				return this.permissionLevelDropDown.SelectedValue;
			}
			set
			{
				this.EnsureChildControls();
				if (base.ControlMode == SPControlMode.Display)
				{
					base.Value = value;
					int num;
					if (SPAccessRequestsUtility.TryParseValueAsInt(value, out num))
					{
						this.SetPermissionLevelLabelText(num);
						return;
					}
				}
				else
				{
					string text = ((value == null) ? null : value.ToString());
					this.permissionLevelDropDown.SelectedValue = text;
				}
			}
		}

		// Token: 0x06015634 RID: 87604 RVA: 0x0083A6D0 File Offset: 0x008388D0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.Field != null)
			{
				base.CreateChildControls();
				if (base.ControlMode == SPControlMode.Display)
				{
					this.permissionLevelLabel = (Label)this.TemplateContainer.FindControl("PermissionLevelLabel");
					int num;
					if (SPAccessRequestsUtility.TryParseValueAsInt(this.ItemFieldValue, out num))
					{
						this.SetPermissionLevelLabelText(num);
						return;
					}
				}
				else
				{
					this.permissionLevelDropDown = (DropDownList)this.TemplateContainer.FindControl("PermissionLevelDropDown");
					if (!this.Page.IsPostBack)
					{
						if (this.IsRoleDefinitionMode)
						{
							if (this.ReferencedRoleDefinitions == null)
							{
								return;
							}
							using (IEnumerator enumerator = this.ReferencedRoleDefinitions.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj = enumerator.Current;
									SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj;
									string text = SPEncode.HtmlEncode(sproleDefinition.Name);
									string text2 = sproleDefinition.Id.ToString(CultureInfo.InvariantCulture);
									ListItem listItem = new ListItem(text, text2);
									this.permissionLevelDropDown.Items.Add(listItem);
								}
								return;
							}
						}
						foreach (object obj2 in this.ReferencedGroups)
						{
							SPGroup spgroup = (SPGroup)obj2;
							bool flag = true;
							string text3 = SPEncode.HtmlEncode(AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(spgroup, this.TargetRoleAssignments, flag));
							string text4 = spgroup.ID.ToString(CultureInfo.InvariantCulture);
							ListItem listItem2 = new ListItem(text3, text4);
							this.permissionLevelDropDown.Items.Add(listItem2);
						}
					}
				}
			}
		}

		// Token: 0x06015635 RID: 87605 RVA: 0x0083A890 File Offset: 0x00838A90
		private void SetPermissionLevelLabelText(int permissionLevel)
		{
			if (this.IsRoleDefinitionMode)
			{
				SPRoleDefinition sproleDefinition = null;
				if (this.ReferencedRoleDefinitions != null)
				{
					sproleDefinition = this.ReferencedRoleDefinitions.GetByIdNoThrow(permissionLevel);
				}
				if (sproleDefinition != null)
				{
					this.permissionLevelLabel.Text = sproleDefinition.Name;
					return;
				}
			}
			else
			{
				SPGroup byIDNoThrow = this.ReferencedGroups.GetByIDNoThrow(permissionLevel);
				if (byIDNoThrow != null)
				{
					bool flag = true;
					this.permissionLevelLabel.Text = AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(byIDNoThrow, this.TargetRoleAssignments, flag);
				}
			}
		}

		// Token: 0x06015636 RID: 87606 RVA: 0x0083A8FC File Offset: 0x00838AFC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			base.Validate();
			string text = null;
			string text2 = ((this.Value == null) ? null : this.Value.ToString());
			int num;
			if (this.Field.Required && string.IsNullOrEmpty(text2))
			{
				text = SPResource.GetString(CultureInfo.CurrentCulture, "AccessRequestsPermissionLevelFieldRequired", new object[] { this.Field.Title });
			}
			else if (!SPAccessRequestsUtility.TryParseValueAsInt(this.Value, out num))
			{
				text = SPResource.GetString(CultureInfo.CurrentCulture, "AccessRequestsPermissionLevelFieldValueMustBeInteger", new object[] { this.Field.Title });
			}
			else if (this.IsRoleDefinitionMode)
			{
				if (this.ReferencedRoleDefinitions == null || this.ReferencedRoleDefinitions.GetByIdNoThrow(num) == null)
				{
					text = SPResource.GetString(CultureInfo.CurrentCulture, "AccessRequestsPermissionLevelFieldUnavailablePermissionLevelID", new object[] { num });
				}
			}
			else if (this.ReferencedGroups.GetByIDNoThrow(num) == null)
			{
				text = SPResource.GetString(CultureInfo.CurrentCulture, "AccessRequestsPermissionLevelFieldUnavailableGroupID", new object[] { num });
			}
			if (text != null)
			{
				base.ErrorMessage = text;
				base.IsValid = true;
			}
		}

		// Token: 0x0400DDE5 RID: 56805
		private const string DisplayRenderingTemplateName = "AccessRequestsPermissionLevelFieldControlForDisplay";

		// Token: 0x0400DDE6 RID: 56806
		private const string EditRenderingTemplateName = "AccessRequestsPermissionLevelFieldControl";

		// Token: 0x0400DDE7 RID: 56807
		private const string PermissionLevelDropDownName = "PermissionLevelDropDown";

		// Token: 0x0400DDE8 RID: 56808
		private const string PermissionLevelLabelName = "PermissionLevelLabel";

		// Token: 0x0400DDE9 RID: 56809
		private Label permissionLevelLabel;

		// Token: 0x0400DDEA RID: 56810
		private DropDownList permissionLevelDropDown;

		// Token: 0x0400DDEB RID: 56811
		private bool m_IsRoleDefinitionMode;

		// Token: 0x0400DDEC RID: 56812
		private bool m_IsRoleDefinitionModeSet;

		// Token: 0x0400DDED RID: 56813
		private SPGroupCollection m_referencedGroups;

		// Token: 0x0400DDEE RID: 56814
		private bool m_referencedRoleDefinitionsSet;

		// Token: 0x0400DDEF RID: 56815
		private SPRoleDefinitionCollection m_referencedRoleDefinitions;

		// Token: 0x0400DDF0 RID: 56816
		private bool m_TargetRoleAssignmentsSet;

		// Token: 0x0400DDF1 RID: 56817
		private SPRoleAssignmentCollection m_TargetRoleAssignments;
	}
}
