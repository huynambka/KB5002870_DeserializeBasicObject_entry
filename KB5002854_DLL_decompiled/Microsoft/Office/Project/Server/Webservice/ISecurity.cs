using System;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("Security")]
public interface ISecurity
{
	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[PSIWebMethod("Returns true if the current user has the specified Global Permission", "LogOn", IsReadOnlySafeMethod = true)]
	bool CheckUserGlobalPermission(Guid globalPermissionUid);

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[PSIWebMethod("Check if the current user has a list of given global permission", "LogOn", IsReadOnlySafeMethod = true)]
	bool[] CheckUserGlobalPermissions(Guid[] globalPermissionUids);

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[PSIWebMethod("Returns true if the current user has the specified Category Permission on the specified Object", "LogOn", IsReadOnlySafeMethod = true)]
	bool CheckUserObjectPermission(Guid objectUid, Guid objectTypeUid, Guid categoryPermissionUid);

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[PSIWebMethod("Check if the current user has a list of given Category permissions on the specified Object", "LogOn", IsReadOnlySafeMethod = true)]
	bool[] CheckUserObjectPermissions(Guid objectUid, Guid objectTypeUid, Guid[] categoryPermissionUids);

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[PSIWebMethod("Returns true if the current user has the specified Category Permission on the specified Project", "LogOn", IsReadOnlySafeMethod = true)]
	bool CheckUserProjectPermission(Guid projectUid, Guid categoryPermissionUid);

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[PSIWebMethod("Check if the current user has a list of given Category permissions on the specified Project", "LogOn", IsReadOnlySafeMethod = true)]
	bool[] CheckUserProjectPermissions(Guid projectUid, Guid[] categoryPermissionUids);

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[PSIWebMethod("Returns true if the current user has the specified Category Permission on the specified Resource", "LogOn", IsReadOnlySafeMethod = true)]
	bool CheckUserResourcePermission(Guid resourceUid, Guid categoryPermissionUid);

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[PSIWebMethod("Check if the current user has a list of given Category permissions on the specified Resource", "LogOn", IsReadOnlySafeMethod = true)]
	bool[] CheckUserResourcePermissions(Guid resourceUid, Guid[] categoryPermissionUids);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Sets groups with the data in the DataSet.", "ManageUsersAndGroups")]
	void SetGroups(SecurityGroupsDataSet group);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Creates multiple groups with the data in the DataSet.", "ManageUsersAndGroups")]
	void CreateGroups(SecurityGroupsDataSet groups);

	[PSIWebMethod("Reads all of a Group's data.", "ManageUsersAndGroups", IsReadOnlySafeMethod = true)]
	SecurityGroupsDataSet ReadGroup(Guid groupUid);

	[PSIWebMethod("Reads a list of all Groups.", true, new string[] { "ManageSecurity", "ManageUsersAndGroups" }, IsReadOnlySafeMethod = true)]
	SecurityGroupsDataSet ReadGroupList();

	[PSIWebMethod("Deletes all of the groups with the specified WSEC_GRP_UIDs.", "ManageUsersAndGroups")]
	void DeleteGroups(Guid[] groupUids);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Creates a single Category with the data in the DataSet.", "ManageSecurity")]
	void CreateCategories(SecurityCategoriesDataSet categories);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Updates Security Categories with the data in the DataSet.", "ManageSecurity")]
	void SetCategories(SecurityCategoriesDataSet categories);

	[PSIWebMethod("Reads all of a Category's data.", "ManageSecurity", IsReadOnlySafeMethod = true)]
	SecurityCategoriesDataSet ReadCategory(Guid categoryUid);

	[PSIWebMethod("Reads the list of all Categories.", true, new string[] { "ManageSecurity", "ManageUsersAndGroups", "ManageViews" }, IsReadOnlySafeMethod = true)]
	SecurityCategoriesDataSet ReadCategoryList();

	[PSIWebMethod("Reads all of the Global Permissions.", "LogOn", IsReadOnlySafeMethod = true)]
	PermissionDataSet ReadGlobalPermissions();

	[PSIWebMethod("Reads all of the Category Permissions.", "LogOn", IsReadOnlySafeMethod = true)]
	PermissionDataSet ReadCategoryPermissions();

	[PSIWebMethod("Deletes all of the categories with the specified WSEC_CAT_UIDs.", "ManageSecurity")]
	void DeleteCategories(Guid[] categoryUids);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Creates Project Categories", "CustomPermissions")]
	void CreateProjectCategories(SecurityProjectCategoriesDataSet categories);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Modifies (add or delete subitems) security Project Categories data", "CustomPermissions")]
	void UpdateProjectCategories(SecurityProjectCategoriesDataSet categories);

	[PSIWebMethod("Deletes Project Categories", "CustomPermissions")]
	void DeleteProjectCategories(Guid[] projUids);

	[PSIWebMethod("Reads Project Category", "CustomPermissions", IsReadOnlySafeMethod = true)]
	SecurityProjectCategoriesDataSet ReadProjectCategory(Guid projUid);

	[PSIWebMethod("Reads Project Categories Permissions", "LogOn", IsReadOnlySafeMethod = true)]
	PermissionDataSet ReadProjectCategoryPermissionsAll();

	[Obsolete("Organizational permissions functionality has been removed.")]
	[PSIWebMethod("Read all organization permissions", true, new string[] { "ManageSecurity", "ManageServerConfiguration", "ManageUsersAndGroups" }, IsReadOnlySafeMethod = true)]
	SecurityOrganizationalPermissionsDataSet ReadOrganizationalPermissions();

	[InProcessInvocationRequiresSerialization]
	[Obsolete("Organizational permissions functionality has been removed.")]
	[PSIWebMethod("Update organization permissions", "ManageServerConfiguration")]
	void UpdateOrganizationalPermissions(SecurityOrganizationalPermissionsDataSet permissions);

	[PSIWebMethod("Reads all of a Template's data.", true, new string[] { "ManageSecurity", "ManageUsersAndGroups" }, IsReadOnlySafeMethod = true)]
	SecurityTemplatesDataSet ReadTemplate(Guid templateUid);

	[PSIWebMethod("Reads the Name and Guid of all Templates.", true, new string[] { "ManageSecurity", "ManageUsersAndGroups" }, IsReadOnlySafeMethod = true)]
	SecurityTemplatesDataSet ReadTemplateList();

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Sets the specified Templates.", "ManageSecurity")]
	void SetTemplates(SecurityTemplatesDataSet templates);

	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("Creates Templates.", "ManageSecurity")]
	void CreateTemplates(SecurityTemplatesDataSet templates);

	[PSIWebMethod("Deletes Templates.", "ManageSecurity")]
	void DeleteTemplates(Guid[] templateUids);

	[PSIWebMethod("Reads the current permission mode", "LogOn", IsReadOnlySafeMethod = true)]
	Microsoft.Office.Project.Server.Library.Security.PermissionMode ReadPermissionMode();
}
