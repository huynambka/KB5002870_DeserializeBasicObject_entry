using System;
using System.Web.Services;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/directory/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class UserGroup : GenericService, ISoapServiceUserGroup
{
	private IUserGroup m_UserGroupImpl;

	public UserGroup()
	{
		m_UserGroupImpl = base.Factory.CreateUserGroup();
	}

	[WebMethod]
	public SoapXmlElement GetUserCollectionFromSite()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetUserCollectionFromSite());
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetUserCollectionFromWeb()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetUserCollectionFromWeb());
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetAllUserCollectionFromWeb()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetAllUserCollectionFromWeb());
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetUserCollectionFromGroup(string groupName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetUserCollectionFromGroup(groupName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetUserCollectionFromRole(string roleName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetUserCollectionFromRole(roleName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetUserCollection(SoapXmlElement userLoginNamesXml)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetUserCollection(SoapXml.SoapXmlElement2String(userLoginNamesXml)));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetUserInfo(string userLoginName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetUserInfo(userLoginName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetCurrentUserInfo()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetCurrentUserInfo());
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void AddUserToGroup(string groupName, string userName, string userLoginName, string userEmail, string userNotes)
	{
		try
		{
			m_UserGroupImpl.AddUserToGroup(groupName, userName, userLoginName, userEmail, userNotes);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void AddUserCollectionToGroup(string groupName, SoapXmlElement usersInfoXml)
	{
		try
		{
			m_UserGroupImpl.AddUserCollectionToGroup(groupName, SoapXml.SoapXmlElement2String(usersInfoXml));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void AddUserToRole(string roleName, string userName, string userLoginName, string userEmail, string userNotes)
	{
		try
		{
			m_UserGroupImpl.AddUserToRole(roleName, userName, userLoginName, userEmail, userNotes);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void AddUserCollectionToRole(string roleName, SoapXmlElement usersInfoXml)
	{
		try
		{
			m_UserGroupImpl.AddUserCollectionToRole(roleName, SoapXml.SoapXmlElement2String(usersInfoXml));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void UpdateUserInfo(string userLoginName, string userName, string userEmail, string userNotes)
	{
		try
		{
			m_UserGroupImpl.UpdateUserInfo(userLoginName, userName, userEmail, userNotes);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RemoveUserFromSite(string userLoginName)
	{
		try
		{
			m_UserGroupImpl.RemoveUserFromSite(userLoginName);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RemoveUserCollectionFromSite(SoapXmlElement userLoginNamesXml)
	{
		try
		{
			m_UserGroupImpl.RemoveUserCollectionFromSite(SoapXml.SoapXmlElement2String(userLoginNamesXml));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RemoveUserFromWeb(string userLoginName)
	{
		try
		{
			m_UserGroupImpl.RemoveUserFromWeb(userLoginName);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RemoveUserFromGroup(string groupName, string userLoginName)
	{
		try
		{
			m_UserGroupImpl.RemoveUserFromGroup(groupName, userLoginName);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RemoveUserCollectionFromGroup(string groupName, SoapXmlElement userLoginNamesXml)
	{
		try
		{
			m_UserGroupImpl.RemoveUserCollectionFromGroup(groupName, SoapXml.SoapXmlElement2String(userLoginNamesXml));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RemoveUserFromRole(string roleName, string userLoginName)
	{
		try
		{
			m_UserGroupImpl.RemoveUserFromRole(roleName, userLoginName);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RemoveUserCollectionFromRole(string roleName, SoapXmlElement userLoginNamesXml)
	{
		try
		{
			m_UserGroupImpl.RemoveUserCollectionFromRole(roleName, SoapXml.SoapXmlElement2String(userLoginNamesXml));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetGroupCollectionFromSite()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetGroupCollectionFromSite());
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetGroupCollectionFromWeb()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetGroupCollectionFromWeb());
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetGroupCollectionFromRole(string roleName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetGroupCollectionFromRole(roleName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetGroupCollectionFromUser(string userLoginName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetGroupCollectionFromUser(userLoginName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetGroupCollection(SoapXmlElement groupNamesXml)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetGroupCollection(SoapXml.SoapXmlElement2String(groupNamesXml)));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetGroupInfo(string groupName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetGroupInfo(groupName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void AddGroup(string groupName, string ownerIdentifier, string ownerType, string defaultUserLoginName, string description)
	{
		try
		{
			m_UserGroupImpl.AddGroup(groupName, ownerIdentifier, ownerType, defaultUserLoginName, description);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void AddGroupToRole(string roleName, string groupName)
	{
		try
		{
			m_UserGroupImpl.AddGroupToRole(roleName, groupName);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void UpdateGroupInfo(string oldGroupName, string groupName, string ownerIdentifier, string ownerType, string description)
	{
		try
		{
			m_UserGroupImpl.UpdateGroupInfo(oldGroupName, groupName, ownerIdentifier, ownerType, description);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RemoveGroup(string groupName)
	{
		try
		{
			m_UserGroupImpl.RemoveGroup(groupName);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RemoveGroupFromRole(string roleName, string groupName)
	{
		try
		{
			m_UserGroupImpl.RemoveGroupFromRole(roleName, groupName);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetRoleCollectionFromWeb()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetRoleCollectionFromWeb());
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetRoleCollectionFromGroup(string groupName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetRoleCollectionFromGroup(groupName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetRoleCollectionFromUser(string userLoginName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetRoleCollectionFromUser(userLoginName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetRoleCollection(SoapXmlElement roleNamesXml)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetRoleCollection(SoapXml.SoapXmlElement2String(roleNamesXml)));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetRoleInfo(string roleName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetRoleInfo(roleName));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void AddRole(string roleName, string description, int permissionMask)
	{
		try
		{
			m_UserGroupImpl.AddRole(roleName, description, permissionMask);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void AddRoleDef(string roleName, string description, ulong permissionMask)
	{
		try
		{
			m_UserGroupImpl.AddRoleDef(roleName, description, permissionMask);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void UpdateRoleInfo(string oldRoleName, string roleName, string description, int permissionMask)
	{
		try
		{
			m_UserGroupImpl.UpdateRoleInfo(oldRoleName, roleName, description, permissionMask);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void UpdateRoleDefInfo(string oldRoleName, string roleName, string description, ulong permissionMask)
	{
		try
		{
			m_UserGroupImpl.UpdateRoleDefInfo(oldRoleName, roleName, description, permissionMask);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void RemoveRole(string roleName)
	{
		try
		{
			m_UserGroupImpl.RemoveRole(roleName);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetUserLoginFromEmail(SoapXmlElement emailXml)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetUserLoginFromEmail(SoapXml.SoapXmlElement2String(emailXml)));
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetRolesAndPermissionsForCurrentUser()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetRolesAndPermissionsForCurrentUser());
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement GetRolesAndPermissionsForSite()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		try
		{
			return new SoapXmlElement(m_UserGroupImpl.GetRolesAndPermissionsForSite());
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}
}
