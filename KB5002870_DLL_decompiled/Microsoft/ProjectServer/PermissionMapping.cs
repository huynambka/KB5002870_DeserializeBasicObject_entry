using System.Collections.Generic;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.ProjectServer;

internal class PermissionMapping
{
	public enum PermissionType
	{
		Global,
		Project,
		Resource
	}

	internal static IReadOnlyDictionary<PermissionType, string[]> PermissionTypeToNameMap = new Dictionary<PermissionType, string[]>
	{
		{
			PermissionType.Global,
			new string[2] { "Projects.Add", "Resources.Add" }
		},
		{
			PermissionType.Project,
			new string[3] { "Project.Read", "Project.ReadWrite", "Project.Delete" }
		},
		{
			PermissionType.Resource,
			new string[3] { "Resource.Read", "Resource.ReadWrite", "Resource.Delete" }
		}
	};

	public static bool HasPermission(string permissionName, PermissionBitmask globalPermissionMask, PermissionBitmask categoryPermissionMask)
	{
		bool result = false;
		switch (permissionName)
		{
		case "Projects.Add":
			result = globalPermissionMask[PSSecurityGlobalPermission.NewProject];
			break;
		case "Resources.Add":
			result = globalPermissionMask[PSSecurityGlobalPermission.NewResource] || globalPermissionMask[PSSecurityGlobalPermission.ManageUsersAndGroups] || globalPermissionMask[PSSecurityGlobalPermission.ManageActiveDirectorySettings];
			break;
		case "Project.Read":
			result = categoryPermissionMask[PSSecurityCategoryPermission.OpenProject];
			break;
		case "Project.ReadWrite":
			result = categoryPermissionMask[PSSecurityCategoryPermission.SaveProject] && categoryPermissionMask[PSSecurityCategoryPermission.PublishProject] && categoryPermissionMask[PSSecurityCategoryPermission.CreateNewTaskOrAssignment] && categoryPermissionMask[PSSecurityCategoryPermission.EditProjectProperties] && categoryPermissionMask[PSSecurityCategoryPermission.BuildTeamOnProject];
			break;
		case "Project.Delete":
			result = categoryPermissionMask[PSSecurityCategoryPermission.DeleteProject] || globalPermissionMask[PSSecurityGlobalPermission.CleanupProjectServerDatabase];
			break;
		case "Resource.Read":
			result = categoryPermissionMask[PSSecurityCategoryPermission.ViewEnterpriseResourceData];
			break;
		case "Resource.ReadWrite":
			result = categoryPermissionMask[PSSecurityCategoryPermission.EditEnterpriseResourceData];
			break;
		case "Resource.Delete":
			result = globalPermissionMask[PSSecurityGlobalPermission.CleanupProjectServerDatabase];
			break;
		}
		return result;
	}
}
