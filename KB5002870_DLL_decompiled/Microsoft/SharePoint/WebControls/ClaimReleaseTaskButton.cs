using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ClaimReleaseTaskButton : FormButton
{
	private enum CRButtonMode
	{
		Claim,
		Release,
		Hidden,
		Uninitialized
	}

	private string m_command = "Ribbon.ListForm.Display.Manage.ClaimReleaseTask";

	private CRButtonMode ButtonMode
	{
		get
		{
			object obj = ViewState["CRButtonMode"];
			if (obj == null)
			{
				CRButtonMode mode = GetMode(ControlMode, base.List, base.ListItem, base.Web.CurrentUser);
				ViewState["CRButtonMode"] = mode;
				return mode;
			}
			return (CRButtonMode)obj;
		}
	}

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand => m_command;

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return ButtonMode != CRButtonMode.Hidden;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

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

	[Conditional("DEBUG")]
	internal static void AssertNotMultiValueField(SPField field)
	{
		if (field != null)
		{
			SPFieldLookup sPFieldLookup = field as SPFieldLookup;
		}
	}

	private bool IsTaskAssignedToMyGroup(SPListItem li)
	{
		try
		{
			string text = (string)li["TaskGroup"];
			if (text == (string)li["AssignedTo"] && !string.IsNullOrEmpty(text))
			{
				SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue(text);
				return base.Web.Request.IsCurrentUserMemberOfGroup(sPFieldLookupValue.LookupId);
			}
		}
		catch (SPException)
		{
		}
		return false;
	}

	private CRButtonMode GetMode(SPControlMode mode, SPList l, SPListItem li, SPUser user)
	{
		if (mode != SPControlMode.Display && mode != SPControlMode.Edit)
		{
			return CRButtonMode.Hidden;
		}
		if (l.BaseTemplate != SPListTemplateType.Tasks)
		{
			return CRButtonMode.Hidden;
		}
		if (li == null || li.IsNew)
		{
			return CRButtonMode.Hidden;
		}
		if (!li.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems))
		{
			return CRButtonMode.Hidden;
		}
		if (li.Fields.GetFieldById(SPBuiltInFieldId.Completed, bThrowException: false) is SPFieldBoolean && li[SPBuiltInFieldId.Completed] != null && (bool)li[SPBuiltInFieldId.Completed])
		{
			return CRButtonMode.Hidden;
		}
		if (!(li.Fields.GetField("TaskGroup", bThrowException: false) is SPFieldLookup { AllowMultipleValues: false }) || li["TaskGroup"] == null)
		{
			return CRButtonMode.Hidden;
		}
		if (!(li.Fields.GetField("AssignedTo", bThrowException: false) is SPFieldLookup { AllowMultipleValues: false }))
		{
			return CRButtonMode.Hidden;
		}
		if (IsTaskAssignedToMyGroup(li))
		{
			return CRButtonMode.Claim;
		}
		SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue((string)li["AssignedTo"]);
		if (sPFieldLookupValue.LookupId == user.ID)
		{
			return CRButtonMode.Release;
		}
		return CRButtonMode.Hidden;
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
			if (ButtonMode == CRButtonMode.Claim)
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("GroupTaskAssignmentClaim"));
				ToolTip = SPHttpUtility.NoEncode(SPResource.GetString("GroupTaskAssignmentClaimTooltip"));
			}
			else if (ButtonMode == CRButtonMode.Release)
			{
				base.Text = SPHttpUtility.NoEncode(SPResource.GetString("GroupTaskAssignmentRelease"));
				ToolTip = SPHttpUtility.NoEncode(SPResource.GetString("GroupTaskAssignmentReleaseTooltip"));
			}
		}
		if (string.IsNullOrEmpty(base.ImageUrl))
		{
			if (ButtonMode == CRButtonMode.Claim)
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

	protected override void OnClick(EventArgs e)
	{
		Page.Validate();
		if (Page.IsValid)
		{
			DoClaimOrRelease();
			SPUtility.Redirect(RedirectUrl, SPRedirectFlags.Default, Context);
		}
	}

	private void DoClaimOrRelease()
	{
		if (!Visible)
		{
			return;
		}
		SPListItem sPListItem = base.Item as SPListItem;
		SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(base.Web, sPListItem[SPBuiltInFieldId.AssignedTo].ToString());
		if (ButtonMode == CRButtonMode.Claim)
		{
			SPFieldUserValue sPFieldUserValue2 = new SPFieldUserValue(base.Web, sPListItem[SPBuiltInFieldId.TaskGroup].ToString());
			if (sPFieldUserValue.LookupId != sPFieldUserValue2.LookupId)
			{
				throw new SPException(SPResource.GetString("GroupTaskAssignmentClaimFailed"));
			}
			sPListItem[SPBuiltInFieldId.AssignedTo] = base.Web.CurrentUser;
		}
		else if (ButtonMode == CRButtonMode.Release)
		{
			if (sPFieldUserValue.LookupId != base.Web.CurrentUser.ID)
			{
				throw new SPException(SPResource.GetString("GroupTaskAssignmentReleaseFailed"));
			}
			sPListItem[SPBuiltInFieldId.AssignedTo] = sPListItem[SPBuiltInFieldId.TaskGroup];
		}
		object obj = sPListItem[SPBuiltInFieldId.ContentTypeId];
		if (((!(obj is string id)) ? ((SPContentTypeId)obj) : new SPContentTypeId(id)).IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
		{
			SPWorkflowTask.AlterTask(sPListItem, null, fSynchronous: true);
		}
		else
		{
			sPListItem.Update();
		}
	}
}
