using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AccessRequestsPermissionLevelFieldControl : BaseFieldControl
{
	private const string DisplayRenderingTemplateName = "AccessRequestsPermissionLevelFieldControlForDisplay";

	private const string EditRenderingTemplateName = "AccessRequestsPermissionLevelFieldControl";

	private const string PermissionLevelDropDownName = "PermissionLevelDropDown";

	private const string PermissionLevelLabelName = "PermissionLevelLabel";

	private Label permissionLevelLabel;

	private DropDownList permissionLevelDropDown;

	private bool m_IsRoleDefinitionMode;

	private bool m_IsRoleDefinitionModeSet;

	private SPGroupCollection m_referencedGroups;

	private bool m_referencedRoleDefinitionsSet;

	private SPRoleDefinitionCollection m_referencedRoleDefinitions;

	private bool m_TargetRoleAssignmentsSet;

	private SPRoleAssignmentCollection m_TargetRoleAssignments;

	private bool CanGrantPermission
	{
		get
		{
			if (TargetWeb.HasUniqueRoleAssignments)
			{
				return TargetWeb.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
			}
			return false;
		}
	}

	protected override string DefaultTemplateName
	{
		get
		{
			if (base.ControlMode != SPControlMode.Display)
			{
				return "AccessRequestsPermissionLevelFieldControl";
			}
			return DisplayTemplateName;
		}
	}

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

	private bool IsRoleDefinitionMode
	{
		get
		{
			if (!m_IsRoleDefinitionModeSet)
			{
				string text = (string)ListItem[SPAccessRequestsUtility.FieldIds.PermissionType];
				if (!string.IsNullOrEmpty(text))
				{
					m_IsRoleDefinitionMode = text.Equals("Role Definition");
					m_IsRoleDefinitionModeSet = true;
				}
			}
			return m_IsRoleDefinitionMode;
		}
	}

	private SPGroupCollection ReferencedGroups
	{
		get
		{
			if (m_referencedGroups == null)
			{
				m_referencedGroups = TargetWeb.RoleAssignments.Groups;
			}
			return m_referencedGroups;
		}
	}

	private SPRoleDefinitionCollection ReferencedRoleDefinitions
	{
		get
		{
			if (!m_referencedRoleDefinitionsSet)
			{
				m_referencedRoleDefinitions = (CanGrantPermission ? TargetWeb.RoleDefinitions : null);
				m_referencedRoleDefinitionsSet = true;
			}
			return m_referencedRoleDefinitions;
		}
	}

	private SPRoleAssignmentCollection TargetRoleAssignments
	{
		get
		{
			if (!m_TargetRoleAssignmentsSet)
			{
				m_TargetRoleAssignments = null;
				if (TargetWeb.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
				{
					m_TargetRoleAssignments = TargetWeb.RoleAssignments;
				}
				m_TargetRoleAssignmentsSet = true;
			}
			return m_TargetRoleAssignments;
		}
	}

	private SPWeb TargetWeb => ListItem.Web;

	public override object Value
	{
		get
		{
			EnsureChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return base.Value;
			}
			return permissionLevelDropDown.SelectedValue;
		}
		set
		{
			EnsureChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				base.Value = value;
				if (SPAccessRequestsUtility.TryParseValueAsInt(value, out var valueAsInt))
				{
					SetPermissionLevelLabelText(valueAsInt);
				}
			}
			else
			{
				string selectedValue = value?.ToString();
				permissionLevelDropDown.SelectedValue = selectedValue;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (Field == null)
		{
			return;
		}
		base.CreateChildControls();
		if (base.ControlMode == SPControlMode.Display)
		{
			permissionLevelLabel = (Label)TemplateContainer.FindControl("PermissionLevelLabel");
			if (SPAccessRequestsUtility.TryParseValueAsInt(ItemFieldValue, out var valueAsInt))
			{
				SetPermissionLevelLabelText(valueAsInt);
			}
			return;
		}
		permissionLevelDropDown = (DropDownList)TemplateContainer.FindControl("PermissionLevelDropDown");
		if (Page.IsPostBack)
		{
			return;
		}
		if (IsRoleDefinitionMode)
		{
			if (ReferencedRoleDefinitions == null)
			{
				return;
			}
			{
				foreach (SPRoleDefinition referencedRoleDefinition in ReferencedRoleDefinitions)
				{
					string text = SPEncode.HtmlEncode(referencedRoleDefinition.Name);
					string value = referencedRoleDefinition.Id.ToString(CultureInfo.InvariantCulture);
					ListItem item = new ListItem(text, value);
					permissionLevelDropDown.Items.Add(item);
				}
				return;
			}
		}
		foreach (SPGroup referencedGroup in ReferencedGroups)
		{
			bool useFormatStrings = true;
			string text2 = SPEncode.HtmlEncode(AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(referencedGroup, TargetRoleAssignments, useFormatStrings));
			string value2 = referencedGroup.ID.ToString(CultureInfo.InvariantCulture);
			ListItem item2 = new ListItem(text2, value2);
			permissionLevelDropDown.Items.Add(item2);
		}
	}

	private void SetPermissionLevelLabelText(int permissionLevel)
	{
		if (IsRoleDefinitionMode)
		{
			SPRoleDefinition sPRoleDefinition = null;
			if (ReferencedRoleDefinitions != null)
			{
				sPRoleDefinition = ReferencedRoleDefinitions.GetByIdNoThrow(permissionLevel);
			}
			if (sPRoleDefinition != null)
			{
				permissionLevelLabel.Text = sPRoleDefinition.Name;
			}
		}
		else
		{
			SPGroup byIDNoThrow = ReferencedGroups.GetByIDNoThrow(permissionLevel);
			if (byIDNoThrow != null)
			{
				bool useFormatStrings = true;
				permissionLevelLabel.Text = AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(byIDNoThrow, TargetRoleAssignments, useFormatStrings);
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
		base.Validate();
		string text = null;
		string value = ((Value == null) ? null : Value.ToString());
		int valueAsInt;
		if (Field.Required && string.IsNullOrEmpty(value))
		{
			text = SPResource.GetString(CultureInfo.CurrentCulture, "AccessRequestsPermissionLevelFieldRequired", Field.Title);
		}
		else if (!SPAccessRequestsUtility.TryParseValueAsInt(Value, out valueAsInt))
		{
			text = SPResource.GetString(CultureInfo.CurrentCulture, "AccessRequestsPermissionLevelFieldValueMustBeInteger", Field.Title);
		}
		else if (IsRoleDefinitionMode)
		{
			if (ReferencedRoleDefinitions == null || ReferencedRoleDefinitions.GetByIdNoThrow(valueAsInt) == null)
			{
				text = SPResource.GetString(CultureInfo.CurrentCulture, "AccessRequestsPermissionLevelFieldUnavailablePermissionLevelID", valueAsInt);
			}
		}
		else if (ReferencedGroups.GetByIDNoThrow(valueAsInt) == null)
		{
			text = SPResource.GetString(CultureInfo.CurrentCulture, "AccessRequestsPermissionLevelFieldUnavailableGroupID", valueAsInt);
		}
		if (text != null)
		{
			base.ErrorMessage = text;
			base.IsValid = true;
		}
	}
}
