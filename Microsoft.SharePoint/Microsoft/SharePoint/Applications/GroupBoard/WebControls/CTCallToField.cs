using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003573 RID: 13683
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CTCallToField : UserField
	{
		// Token: 0x0601FD55 RID: 130389 RVA: 0x00B091EC File Offset: 0x00B073EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Page.IsPostBack)
			{
				SPFormContext formContext = base.ItemContext.FormContext;
				formContext.OnSaveHandler = (EventHandler)Delegate.Combine(formContext.OnSaveHandler, new EventHandler(this.HandleOnSave));
			}
		}

		// Token: 0x0601FD56 RID: 130390 RVA: 0x00B0923C File Offset: 0x00B0743C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!this.Page.IsPostBack && base.ControlMode == SPControlMode.New)
			{
				int? value = SPRequestParameterUtility.GetValue<int?>(this.Context.Request, "CallTo");
				if (value != null)
				{
					SPUser byID = this.Web.SiteUsers.GetByID(value.Value);
					if (byID != null)
					{
						this.Value = value.Value.ToString(CultureInfo.InvariantCulture) + ";#" + byID.LoginName;
					}
				}
			}
		}

		// Token: 0x0601FD57 RID: 130391 RVA: 0x00B092CC File Offset: 0x00B074CC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection(this.Value as string);
			foreach (SPFieldLookupValue spfieldLookupValue in spfieldLookupValueCollection)
			{
				SPGroup byIDNoThrow = this.Web.SiteGroups.GetByIDNoThrow(spfieldLookupValue.LookupId);
				if (byIDNoThrow != null && !byIDNoThrow.CanCurrentUserViewMembership)
				{
					base.IsValid = false;
					base.ErrorMessage = SPResource.GetString("GroupMemberAccessDenied", new object[0]);
					break;
				}
			}
			base.Validate();
			if (base.IsValid)
			{
				this.UpdateConfirmedToField();
			}
		}

		// Token: 0x0601FD58 RID: 130392 RVA: 0x00B0938C File Offset: 0x00B0758C
		private void UpdateConfirmedToField()
		{
			if (this.Page.IsPostBack)
			{
				base.PeoplePicker.Validate();
			}
			CalltrackConfirmFields calltrackConfirmFields = new CalltrackConfirmFields(this.ListItem);
			calltrackConfirmFields.ComputeFields(this.Value.ToString());
		}

		// Token: 0x0601FD59 RID: 130393 RVA: 0x00B09508 File Offset: 0x00B07708
		private void UpdatePermissions()
		{
			SPUtility.ValidateFormDigest();
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(this.Web.Site.ID))
				{
					using (SPWeb spweb = spsite.OpenWeb(this.Web.ID))
					{
						SPList splist = spweb.Lists[base.ListId];
						SPListItem itemById = splist.GetItemById(this.ListItem.ID);
						bool flag = false;
						object obj = this.ListItem["Confidential"];
						if (obj != null)
						{
							flag = (bool)obj;
						}
						if (flag)
						{
							if (itemById.HasUniqueRoleAssignments)
							{
								itemById.ResetRoleInheritance();
							}
							this.AddRoleOnlyParticipants(itemById, this.Value.ToString(), SPRoleType.Contributor);
							SPRoleDefinitionBindingCollection sproleDefinitionBindingCollection = new SPRoleDefinitionBindingCollection();
							sproleDefinitionBindingCollection.Add(this.Web.RoleDefinitions.GetByType(SPRoleType.Administrator));
							SPUser spuser = GroupBoardUtility.GetAuthor(itemById);
							if (spuser == null)
							{
								spuser = GroupBoardUtility.LogonUser;
							}
							SPRoleAssignment sproleAssignment = new SPRoleAssignment(spuser);
							sproleAssignment.ImportRoleDefinitionBindings(sproleDefinitionBindingCollection);
							itemById.RoleAssignments.Add(sproleAssignment);
						}
						else if (itemById.HasUniqueRoleAssignments)
						{
							itemById.ResetRoleInheritance();
						}
					}
				}
			});
		}

		// Token: 0x0601FD5A RID: 130394 RVA: 0x00B09524 File Offset: 0x00B07724
		private void AddRoleOnlyParticipants(SPListItem listItem, string lookupValue, SPRoleType role)
		{
			listItem.BreakRoleInheritance(false);
			IParticipants participants = ConcreteParticipants.Create(this.Web, lookupValue);
			participants.AddRole(listItem, role);
		}

		// Token: 0x0601FD5B RID: 130395 RVA: 0x00B0954D File Offset: 0x00B0774D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected void HandleOnSave(object sender, EventArgs e)
		{
			base.ItemContext.Item.Update();
			this.UpdatePermissions();
		}
	}
}
