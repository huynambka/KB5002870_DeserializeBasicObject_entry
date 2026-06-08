using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CTCallToField : UserField
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Page.IsPostBack)
		{
			SPFormContext formContext = base.ItemContext.FormContext;
			formContext.OnSaveHandler = (EventHandler)Delegate.Combine(formContext.OnSaveHandler, new EventHandler(HandleOnSave));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Page.IsPostBack || base.ControlMode != SPControlMode.New)
		{
			return;
		}
		int? value = SPRequestParameterUtility.GetValue<int?>(Context.Request, "CallTo");
		if (value.HasValue)
		{
			SPUser byID = Web.SiteUsers.GetByID(value.Value);
			if (byID != null)
			{
				Value = value.Value.ToString(CultureInfo.InvariantCulture) + ";#" + byID.LoginName;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.ControlMode == SPControlMode.Display || !base.IsValid)
		{
			return;
		}
		SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection(Value as string);
		foreach (SPFieldLookupValue item in sPFieldLookupValueCollection)
		{
			SPGroup byIDNoThrow = Web.SiteGroups.GetByIDNoThrow(item.LookupId);
			if (byIDNoThrow != null && !byIDNoThrow.CanCurrentUserViewMembership)
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString("GroupMemberAccessDenied");
				break;
			}
		}
		base.Validate();
		if (base.IsValid)
		{
			UpdateConfirmedToField();
		}
	}

	private void UpdateConfirmedToField()
	{
		if (Page.IsPostBack)
		{
			base.PeoplePicker.Validate();
		}
		CalltrackConfirmFields calltrackConfirmFields = new CalltrackConfirmFields(ListItem);
		calltrackConfirmFields.ComputeFields(Value.ToString());
	}

	private void UpdatePermissions()
	{
		SPUtility.ValidateFormDigest();
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(Web.Site.ID);
			using SPWeb sPWeb = sPSite.OpenWeb(Web.ID);
			SPList sPList = sPWeb.Lists[base.ListId];
			SPListItem itemById = sPList.GetItemById(ListItem.ID);
			bool flag = false;
			object obj = ListItem["Confidential"];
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
				AddRoleOnlyParticipants(itemById, Value.ToString(), SPRoleType.Contributor);
				SPRoleDefinitionBindingCollection roleDefinitionBindings = new SPRoleDefinitionBindingCollection { Web.RoleDefinitions.GetByType(SPRoleType.Administrator) };
				SPUser sPUser = GroupBoardUtility.GetAuthor(itemById);
				if (sPUser == null)
				{
					sPUser = GroupBoardUtility.LogonUser;
				}
				SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(sPUser);
				sPRoleAssignment.ImportRoleDefinitionBindings(roleDefinitionBindings);
				itemById.RoleAssignments.Add(sPRoleAssignment);
			}
			else if (itemById.HasUniqueRoleAssignments)
			{
				itemById.ResetRoleInheritance();
			}
		});
	}

	private void AddRoleOnlyParticipants(SPListItem listItem, string lookupValue, SPRoleType role)
	{
		listItem.BreakRoleInheritance(copyRoleAssignments: false);
		IParticipants participants = ConcreteParticipants.Create(Web, lookupValue);
		participants.AddRole(listItem, role);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected void HandleOnSave(object sender, EventArgs e)
	{
		base.ItemContext.Item.Update();
		UpdatePermissions();
	}
}
