namespace Microsoft.SharePoint.SoapServer;

public interface ISoapServiceUserGroup
{
	SoapXmlElement GetUserCollectionFromSite();

	SoapXmlElement GetUserCollectionFromWeb();

	SoapXmlElement GetAllUserCollectionFromWeb();

	SoapXmlElement GetUserCollectionFromGroup(string strGroupName);

	SoapXmlElement GetUserCollectionFromRole(string strRoleName);

	SoapXmlElement GetUserCollection(SoapXmlElement xeUserLoginNamesXml);

	SoapXmlElement GetUserInfo(string strUserLoginName);

	SoapXmlElement GetCurrentUserInfo();

	void AddUserToGroup(string strGroupName, string strUserName, string strUserLoginName, string strUserEmail, string strUserNotes);

	void AddUserCollectionToGroup(string strGroupName, SoapXmlElement xeUsersInfoXml);

	void AddUserToRole(string strRoleName, string strUserName, string strUserLoginName, string strUserEmail, string strUserNotes);

	void AddUserCollectionToRole(string strRoleName, SoapXmlElement xeUsersInfoXml);

	void UpdateUserInfo(string strUserLoginName, string strUserName, string strUserEmail, string strUserNotes);

	void RemoveUserFromSite(string strUserLoginName);

	void RemoveUserCollectionFromSite(SoapXmlElement xeUserLoginNamesXml);

	void RemoveUserFromWeb(string strUserLoginName);

	void RemoveUserFromGroup(string strGroupName, string strUserLoginName);

	void RemoveUserCollectionFromGroup(string strGroupName, SoapXmlElement xeUserLoginNamesXml);

	void RemoveUserFromRole(string strRoleName, string strUserLoginName);

	void RemoveUserCollectionFromRole(string strRoleName, SoapXmlElement xeUserLoginNamesXml);

	SoapXmlElement GetGroupCollectionFromSite();

	SoapXmlElement GetGroupCollectionFromWeb();

	SoapXmlElement GetGroupCollectionFromRole(string strRoleName);

	SoapXmlElement GetGroupCollectionFromUser(string strUserLoginName);

	SoapXmlElement GetGroupCollection(SoapXmlElement xeGroupNamesXml);

	SoapXmlElement GetGroupInfo(string strGroupName);

	void AddGroup(string strGroupName, string strOwnerIdentifier, string strOwnerType, string strDefaultUserLoginName, string strDescription);

	void AddGroupToRole(string strRoleName, string strGroupName);

	void UpdateGroupInfo(string strOldGroupName, string strGroupName, string strOwnerIdentifier, string strOwnerType, string strDescription);

	void RemoveGroup(string strGroupName);

	void RemoveGroupFromRole(string strRoleName, string strGroupName);

	SoapXmlElement GetRoleCollectionFromWeb();

	SoapXmlElement GetRoleCollectionFromGroup(string strGroupName);

	SoapXmlElement GetRoleCollectionFromUser(string strUserLoginName);

	SoapXmlElement GetRoleCollection(SoapXmlElement xeRoleNamesXml);

	SoapXmlElement GetRoleInfo(string strRoleName);

	void AddRole(string strRoleName, string strDescription, int permissionMask);

	void AddRoleDef(string strRoleName, string strDescription, ulong permissionMask);

	void UpdateRoleInfo(string strOldRoleName, string strRoleName, string strDescription, int permissionMask);

	void UpdateRoleDefInfo(string strOldRoleName, string strRoleName, string strDescription, ulong permissionMask);

	void RemoveRole(string strRoleName);

	SoapXmlElement GetUserLoginFromEmail(SoapXmlElement xeEmailXml);

	SoapXmlElement GetRolesAndPermissionsForCurrentUser();

	SoapXmlElement GetRolesAndPermissionsForSite();
}
