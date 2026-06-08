using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001186 RID: 4486
	internal static class AccessRequestsHelper
	{
		// Token: 0x0600B3C0 RID: 46016 RVA: 0x004844AC File Offset: 0x004826AC
		public static List<int> GetAssociatedGroups(SPWeb targetWeb)
		{
			List<int> list = new List<int>();
			foreach (object obj in targetWeb.RoleAssignments.Groups)
			{
				SPGroup spgroup = (SPGroup)obj;
				list.Add(spgroup.ID);
			}
			return list;
		}

		// Token: 0x0600B3C1 RID: 46017 RVA: 0x00484518 File Offset: 0x00482718
		public static string GetGroupNameWithRoleDefinitionNames(SPGroup group, SPRoleAssignmentCollection roleAssignments, bool useFormatStrings)
		{
			string text = group.Name;
			if (roleAssignments != null)
			{
				bool flag = false;
				string groupRoleDefinitionNames = AccessRequestsHelper.GetGroupRoleDefinitionNames(group, roleAssignments, useFormatStrings, flag);
				if (useFormatStrings)
				{
					text = SPResource.GetString(CultureInfo.CurrentCulture, "ACLGroupWithRoleDefinitionNamesFormat", new object[] { text, groupRoleDefinitionNames });
				}
				else
				{
					text = text + " [" + groupRoleDefinitionNames + "]";
				}
			}
			return text;
		}

		// Token: 0x0600B3C2 RID: 46018 RVA: 0x00484574 File Offset: 0x00482774
		public static string GetGroupRoleDefinitionNames(SPGroup group, SPRoleAssignmentCollection roleAssignments, bool useFormatStrings, bool wrapInDescriptionTooltip)
		{
			string text = null;
			StringBuilder stringBuilder = new StringBuilder();
			if (group != null && roleAssignments != null)
			{
				SPRoleAssignment roleAssignmentForGroup = AccessRequestsHelper.GetRoleAssignmentForGroup(group, roleAssignments);
				if (roleAssignmentForGroup != null)
				{
					foreach (object obj in roleAssignmentForGroup.RoleDefinitionBindings)
					{
						SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj;
						if (sproleDefinition.Type != SPRoleType.Guest)
						{
							string text2 = sproleDefinition.Name;
							if (useFormatStrings)
							{
								if (wrapInDescriptionTooltip)
								{
									text2 = string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-tooltip\" title=\"{0}\">{1}</span>", new object[]
									{
										SPHttpUtility.HtmlEncode(sproleDefinition.Description),
										SPHttpUtility.HtmlEncode(text2)
									});
								}
								if (!string.IsNullOrEmpty(text))
								{
									text = SPResource.GetString(CultureInfo.CurrentCulture, "ACLGroupRoleDefinitionNamesFormat", new object[] { text, text2 });
								}
								else
								{
									text = text2;
								}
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
			}
			if (useFormatStrings)
			{
				if (string.IsNullOrEmpty(text))
				{
					string text3 = SPResource.GetString(CultureInfo.CurrentCulture, "NoAccess", new object[0]);
					if (wrapInDescriptionTooltip)
					{
						text3 = string.Format(CultureInfo.InvariantCulture, "<span class=\"ms-tooltip\" title=\"{0}\">{1}</span>", new object[] { text3, text3 });
					}
					text = text3;
				}
			}
			else
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append(SPResource.GetString(CultureInfo.CurrentCulture, "NoAccess", new object[0]));
				}
				text = stringBuilder.ToString();
			}
			return text;
		}

		// Token: 0x0600B3C3 RID: 46019 RVA: 0x00484714 File Offset: 0x00482914
		public static SPRoleAssignment GetRoleAssignmentForGroup(SPGroup group, SPRoleAssignmentCollection roleAssignments)
		{
			SPRoleAssignment sproleAssignment = null;
			if (group != null && roleAssignments != null)
			{
				foreach (object obj in roleAssignments)
				{
					SPRoleAssignment sproleAssignment2 = (SPRoleAssignment)obj;
					if (sproleAssignment2.Member.ID == group.ID)
					{
						sproleAssignment = sproleAssignment2;
						break;
					}
				}
			}
			return sproleAssignment;
		}

		// Token: 0x0600B3C4 RID: 46020 RVA: 0x00484784 File Offset: 0x00482984
		public static List<int> ParseAssociateGroupsFromString(string str)
		{
			List<int> list = new List<int>();
			if (!string.IsNullOrEmpty(str))
			{
				foreach (string text in str.Split(new char[] { ';' }))
				{
					int num;
					if (!string.IsNullOrEmpty(text) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num) && num > 0 && !list.Contains(num))
					{
						list.Add(num);
					}
				}
			}
			return list;
		}

		// Token: 0x0600B3C5 RID: 46021 RVA: 0x004847F8 File Offset: 0x004829F8
		public static bool DoesGroupHaveEditPermissions(SPGroup group, SPRoleAssignmentCollection roleAssignments)
		{
			if (group != null && roleAssignments != null)
			{
				SPRoleAssignment roleAssignmentForGroup = AccessRequestsHelper.GetRoleAssignmentForGroup(group, roleAssignments);
				if (roleAssignmentForGroup != null)
				{
					foreach (object obj in roleAssignmentForGroup.RoleDefinitionBindings)
					{
						SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj;
						if (sproleDefinition.Type != SPRoleType.Guest && SPSharingPermissionsHelper.PermissionsAreAtLeastContributorLevel(sproleDefinition.BasePermissions))
						{
							return true;
						}
					}
					return false;
				}
			}
			return false;
		}

		// Token: 0x040066FE RID: 26366
		public const string SPANTOOLTIP_FORMAT = "<span class=\"ms-tooltip\" title=\"{0}\">{1}</span>";
	}
}
