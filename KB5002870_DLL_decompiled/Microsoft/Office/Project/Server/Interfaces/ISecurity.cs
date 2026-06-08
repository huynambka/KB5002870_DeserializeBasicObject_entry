using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Security/", Name = "Security")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface ISecurity
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserGlobalPermission", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserGlobalPermissionResponse")]
	bool CheckUserGlobalPermission(Guid globalPermissionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserGlobalPermissions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserGlobalPermissionsResponse")]
	bool[] CheckUserGlobalPermissions(Guid[] globalPermissionUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserObjectPermission", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserObjectPermissionResponse")]
	bool CheckUserObjectPermission(Guid objectUid, Guid objectTypeUid, Guid categoryPermissionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserObjectPermissions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserObjectPermissionsResponse")]
	bool[] CheckUserObjectPermissions(Guid objectUid, Guid objectTypeUid, Guid[] categoryPermissionUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserProjectPermission", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserProjectPermissionResponse")]
	bool CheckUserProjectPermission(Guid projectUid, Guid categoryPermissionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserProjectPermissions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserProjectPermissionsResponse")]
	bool[] CheckUserProjectPermissions(Guid projectUid, Guid[] categoryPermissionUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserResourcePermission", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserResourcePermissionResponse")]
	bool CheckUserResourcePermission(Guid resourceUid, Guid categoryPermissionUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserResourcePermissions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/CheckUserResourcePermissionsResponse")]
	bool[] CheckUserResourcePermissions(Guid resourceUid, Guid[] categoryPermissionUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/SetGroups", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/SetGroupsResponse")]
	void SetGroups(SecurityGroupsDataSet group);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/CreateGroups", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/CreateGroupsResponse")]
	void CreateGroups(SecurityGroupsDataSet groups);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadGroup", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadGroupResponse")]
	SecurityGroupsDataSet ReadGroup(Guid groupUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadGroupList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadGroupListResponse")]
	SecurityGroupsDataSet ReadGroupList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/DeleteGroups", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/DeleteGroupsResponse")]
	void DeleteGroups(Guid[] groupUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/CreateCategories", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/CreateCategoriesResponse")]
	void CreateCategories(SecurityCategoriesDataSet categories);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/SetCategories", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/SetCategoriesResponse")]
	void SetCategories(SecurityCategoriesDataSet categories);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadCategory", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadCategoryResponse")]
	SecurityCategoriesDataSet ReadCategory(Guid categoryUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadCategoryList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadCategoryListResponse")]
	SecurityCategoriesDataSet ReadCategoryList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadGlobalPermissions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadGlobalPermissionsResponse")]
	PermissionDataSet ReadGlobalPermissions();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadCategoryPermissions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadCategoryPermissionsResponse")]
	PermissionDataSet ReadCategoryPermissions();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/DeleteCategories", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/DeleteCategoriesResponse")]
	void DeleteCategories(Guid[] categoryUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/CreateProjectCategories", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/CreateProjectCategoriesResponse")]
	void CreateProjectCategories(SecurityProjectCategoriesDataSet categories);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/UpdateProjectCategories", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/UpdateProjectCategoriesResponse")]
	void UpdateProjectCategories(SecurityProjectCategoriesDataSet categories);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/DeleteProjectCategories", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/DeleteProjectCategoriesResponse")]
	void DeleteProjectCategories(Guid[] projUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadProjectCategory", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadProjectCategoryResponse")]
	SecurityProjectCategoriesDataSet ReadProjectCategory(Guid projUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadProjectCategoryPermissionsAll", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadProjectCategoryPermissionsAllResponse")]
	PermissionDataSet ReadProjectCategoryPermissionsAll();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("Organizational permissions functionality has been removed.")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadOrganizationalPermissions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadOrganizationalPermissionsResponse")]
	SecurityOrganizationalPermissionsDataSet ReadOrganizationalPermissions();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[Obsolete("Organizational permissions functionality has been removed.")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/UpdateOrganizationalPermissions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/UpdateOrganizationalPermissionsResponse")]
	void UpdateOrganizationalPermissions(SecurityOrganizationalPermissionsDataSet permissions);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadTemplate", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadTemplateResponse")]
	SecurityTemplatesDataSet ReadTemplate(Guid templateUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadTemplateList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadTemplateListResponse")]
	SecurityTemplatesDataSet ReadTemplateList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/SetTemplates", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/SetTemplatesResponse")]
	void SetTemplates(SecurityTemplatesDataSet templates);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/CreateTemplates", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/CreateTemplatesResponse")]
	void CreateTemplates(SecurityTemplatesDataSet templates);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/DeleteTemplates", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/DeleteTemplatesResponse")]
	void DeleteTemplates(Guid[] templateUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadPermissionMode", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Security/ReadPermissionModeResponse")]
	Microsoft.Office.Project.Server.Library.Security.PermissionMode ReadPermissionMode();
}
