using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003570 RID: 13680
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CLSendToField : UserField
	{
		// Token: 0x0601FD40 RID: 130368 RVA: 0x00B085B8 File Offset: 0x00B067B8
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

		// Token: 0x0601FD41 RID: 130369 RVA: 0x00B08608 File Offset: 0x00B06808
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
				this.UpdateConfirmedField();
			}
		}

		// Token: 0x0601FD42 RID: 130370 RVA: 0x00B086C8 File Offset: 0x00B068C8
		private void UpdateConfirmedField()
		{
			CirculationConfirmFields circulationConfirmFields = new CirculationConfirmFields(this.ListItem);
			if (this.Page.IsPostBack)
			{
				base.PeoplePicker.Validate();
			}
			circulationConfirmFields.ComputeFields(this.Value.ToString());
		}

		// Token: 0x0601FD43 RID: 130371 RVA: 0x00B08844 File Offset: 0x00B06A44
		private void UpdatePermissions()
		{
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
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

		// Token: 0x0601FD44 RID: 130372 RVA: 0x00B08868 File Offset: 0x00B06A68
		private void AddRoleOnlyParticipants(SPListItem listItem, string lookupValue, SPRoleType role)
		{
			listItem.BreakRoleInheritance(false);
			IParticipants participants = ConcreteParticipants.Create(this.Web, lookupValue);
			participants.AddRole(listItem, role);
		}

		// Token: 0x0601FD45 RID: 130373 RVA: 0x00B08891 File Offset: 0x00B06A91
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected void HandleOnSave(object sender, EventArgs e)
		{
			base.ItemContext.Item.Update();
			this.UpdatePermissions();
		}
	}
}
