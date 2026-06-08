using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class AccessRequestsHelper
{
	public const string SPANTOOLTIP_FORMAT = "<span class=\"ms-tooltip\" title=\"{0}\">{1}</span>";

	public static List<int> GetAssociatedGroups(SPWeb targetWeb)
	{
		List<int> list = new List<int>();
		foreach (SPGroup group in targetWeb.RoleAssignments.Groups)
		{
			list.Add(group.ID);
		}
		return list;
	}

	public static string GetGroupNameWithRoleDefinitionNames(SPGroup group, SPRoleAssignmentCollection roleAssignments, bool useFormatStrings)
	{
		string text = group.Name;
		if (roleAssignments != null)
		{
			bool wrapInDescriptionTooltip = false;
			string groupRoleDefinitionNames = GetGroupRoleDefinitionNames(group, roleAssignments, useFormatStrings, wrapInDescriptionTooltip);
			text = ((!useFormatStrings) ? (text + " [" + groupRoleDefinitionNames + "]") : SPResource.GetString(CultureInfo.CurrentCulture, "ACLGroupWithRoleDefinitionNamesFormat", text, groupRoleDefinitionNames));
		}
		return text;
	}

	public static string GetGroupRoleDefinitionNames(SPGroup group, SPRoleAssignmentCollection roleAssignments, bool useFormatStrings, bool wrapInDescriptionTooltip)
	{
		string text = null;
		StringBuilder stringBuilder = new StringBuilder();
		if (group != null && roleAssignments != null)
		{
			SPRoleAssignment roleAssignmentForGroup = GetRoleAssignmentForGroup(group, roleAssignments);
			if (roleAssignmentForGroup != null)
			{
				foreach (SPRoleDefinition roleDefinitionBinding in roleAssignmentForGroup.RoleDefinitionBindings)
				{
					if (roleDefinitionBinding.Type == SPRoleType.Guest)
					{
						continue;
					}
					string text2 = roleDefinitionBinding.Name;
					if (useFormatStrings)
					{
						if (wrapInDescriptionTooltip)
						{
							text2 = string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-tooltip\" title=\"{0}\">{1}</span>", new object[2]
							{
								SPHttpUtility.HtmlEncode(roleDefinitionBinding.Description),
								SPHttpUtility.HtmlEncode(text2)
							});
						}
						text = (string.IsNullOrEmpty(text) ? text2 : SPResource.GetString(CultureInfo.CurrentCulture, "ACLGroupRoleDefinitionNamesFormat", text, text2));
					}
					else
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(", ");
						}
						stringBuilder.Append(text2);
					}
				}
			}
		}
		if (useFormatStrings)
		{
			if (string.IsNullOrEmpty(text))
			{
				string text3 = SPResource.GetString(CultureInfo.CurrentCulture, "NoAccess");
				if (wrapInDescriptionTooltip)
				{
					text3 = string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-tooltip\" title=\"{0}\">{1}</span>", new object[2] { text3, text3 });
				}
				text = text3;
			}
		}
		else
		{
			if (stringBuilder.Length == 0)
			{
				stringBuilder.Append(SPResource.GetString(CultureInfo.CurrentCulture, "NoAccess"));
			}
			text = stringBuilder.ToString();
		}
		return text;
	}

	public static SPRoleAssignment GetRoleAssignmentForGroup(SPGroup group, SPRoleAssignmentCollection roleAssignments)
	{
		SPRoleAssignment result = null;
		if (group != null && roleAssignments != null)
		{
			foreach (SPRoleAssignment roleAssignment in roleAssignments)
			{
				if (roleAssignment.Member.ID == group.ID)
				{
					result = roleAssignment;
					break;
				}
			}
		}
		return result;
	}

	public static List<int> ParseAssociateGroupsFromString(string str)
	{
		List<int> list = new List<int>();
		if (!string.IsNullOrEmpty(str))
		{
			string[] array = str.Split(';');
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result > 0 && !list.Contains(result))
				{
					list.Add(result);
				}
			}
		}
		return list;
	}

	public static bool DoesGroupHaveEditPermissions(SPGroup group, SPRoleAssignmentCollection roleAssignments)
	{
		if (group != null && roleAssignments != null)
		{
			SPRoleAssignment roleAssignmentForGroup = GetRoleAssignmentForGroup(group, roleAssignments);
			if (roleAssignmentForGroup != null)
			{
				foreach (SPRoleDefinition roleDefinitionBinding in roleAssignmentForGroup.RoleDefinitionBindings)
				{
					if (roleDefinitionBinding.Type != SPRoleType.Guest && SPSharingPermissionsHelper.PermissionsAreAtLeastContributorLevel(roleDefinitionBinding.BasePermissions))
					{
						return true;
					}
				}
			}
		}
		return false;
	}
}
