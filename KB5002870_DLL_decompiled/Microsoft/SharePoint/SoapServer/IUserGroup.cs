using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal interface IUserGroup
{
	SPChunkedStringBuffer GetUserCollectionFromSite();

	SPChunkedStringBuffer GetUserCollectionFromWeb();

	SPChunkedStringBuffer GetAllUserCollectionFromWeb();

	SPChunkedStringBuffer GetUserCollectionFromGroup(string strGroupName);

	SPChunkedStringBuffer GetUserCollectionFromRole(string strRoleName);

	SPChunkedStringBuffer GetUserCollection(string xeUserLoginNamesXml);

	SPChunkedStringBuffer GetUserInfo(string strUserLoginName);

	SPChunkedStringBuffer GetCurrentUserInfo();

	void AddUserToGroup(string strGroupName, string strUserName, string strUserLoginName, string strUserEmail, string strUserNotes);

	void AddUserCollectionToGroup(string strGroupName, string xeUsersInfoXml);

	void AddUserToRole(string strRoleName, string strUserName, string strUserLoginName, string strUserEmail, string strUserNotes);

	void AddUserCollectionToRole(string strRoleName, string xeUsersInfoXml);

	void UpdateUserInfo(string strUserLoginName, string strUserName, string strUserEmail, string strUserNotes);

	void RemoveUserFromSite(string strUserLoginName);

	void RemoveUserCollectionFromSite(string xeUserLoginNamesXml);

	void RemoveUserFromWeb(string strUserLoginName);

	void RemoveUserFromGroup(string strGroupName, string strUserLoginName);

	void RemoveUserCollectionFromGroup(string strGroupName, string xeUserLoginNamesXml);

	void RemoveUserFromRole(string strRoleName, string strUserLoginName);

	void RemoveUserCollectionFromRole(string strRoleName, string xeUserLoginNamesXml);

	SPChunkedStringBuffer GetGroupCollectionFromSite();

	SPChunkedStringBuffer GetGroupCollectionFromWeb();

	SPChunkedStringBuffer GetGroupCollectionFromRole(string strRoleName);

	SPChunkedStringBuffer GetGroupCollectionFromUser(string strUserLoginName);

	SPChunkedStringBuffer GetGroupCollection(string xeGroupNamesXml);

	SPChunkedStringBuffer GetGroupInfo(string strGroupName);

	void AddGroup(string strGroupName, string strOwnerIdentifier, string strOwnerType, string strDefaultUserLoginName, string strDescription);

	void AddGroupToRole(string strRoleName, string strGroupName);

	void UpdateGroupInfo(string strOldGroupName, string strGroupName, string strOwnerIdentifier, string strOwnerType, string strDescription);

	void RemoveGroup(string strGroupName);

	void RemoveGroupFromRole(string strRoleName, string strGroupName);

	SPChunkedStringBuffer GetRoleCollectionFromWeb();

	SPChunkedStringBuffer GetRoleCollectionFromGroup(string strGroupName);

	SPChunkedStringBuffer GetRoleCollectionFromUser(string strUserLoginName);

	SPChunkedStringBuffer GetRoleCollection(string xeRoleNamesXml);

	SPChunkedStringBuffer GetRoleInfo(string strRoleName);

	void AddRole(string strRoleName, string strDescription, int permissionMask);

	void AddRoleDef(string strRoleName, string strDescription, ulong permissionMask);

	void UpdateRoleInfo(string strOldRoleName, string strRoleName, string strDescription, int permissionMask);

	void UpdateRoleDefInfo(string strOldRoleName, string strRoleName, string strDescription, ulong permissionMask);

	void RemoveRole(string strRoleName);

	SPChunkedStringBuffer GetUserLoginFromEmail(string xeEmailXml);

	SPChunkedStringBuffer GetRolesAndPermissionsForCurrentUser();

	SPChunkedStringBuffer GetRolesAndPermissionsForSite();
}
