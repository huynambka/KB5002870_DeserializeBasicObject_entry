using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Services;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class UserGroupImpl : SPBaseImpl, IUserGroup
{
	public UserGroupImpl(WebService webService)
		: base(webService)
	{
	}

	public SPChunkedStringBuffer GetUserCollectionFromSite()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetUserCollectionFromSite");
			base.Web.SiteUsers.GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetUserCollectionFromWeb()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetUserCollectionFromWeb");
			base.Web.Users.GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetAllUserCollectionFromWeb()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetAllUserCollectionFromWeb");
			base.Web.AllUsers.GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetUserCollectionFromGroup(string strGroupName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetUserCollectionFromGroup");
			base.Web.SiteGroups[strGroupName].Users.GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetUserCollectionFromRole(string strRoleName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetUserCollectionFromRole");
			base.Web.Roles[strRoleName].Users.GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetUserCollection(string xeUserLoginNamesXml)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		Globals.FilterBlank(xeUserLoginNamesXml);
		string[] Array = null;
		string[] array = null;
		int iArraySize = 100;
		XmlTextReader reader = null;
		Globals.GetStringArrayFromXML(ref reader, xeUserLoginNamesXml, "Users", "User", "LoginName", ref iArraySize, out Array);
		array = new string[iArraySize];
		System.Array.Copy(Array, array, iArraySize);
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetUserCollection");
			base.Web.SiteUsers.GetCollection(array).GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetUserInfo(string strUserLoginName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetUserInfo");
			base.Web.SiteUsers[strUserLoginName].GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetCurrentUserInfo()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPUser currentUser = base.Web.CurrentUser;
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetUserInfo");
			if (currentUser != null)
			{
				currentUser.GetXml((XmlTextWriter)(object)val2);
			}
			else
			{
				SPUtility.EnsureAuthentication();
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		if (base.Context.Request != null && SPUtility.IsGrooveClientRequest(base.Context.Request.UserAgent))
		{
			string text = "Undefined";
			string value = ((object)(WebTemplate)(-1)).ToString();
			if (base.Web != null)
			{
				text = ((base.Web.CurrentUser != null) ? base.Web.CurrentUser.IsSiteAdmin.ToString() : text);
				value = base.Web.WebTemplateId.ToString();
			}
			SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(19973251u), "Groove GetCurrentUserInfo request", (string)null, default(Guid), (SPLogType)1, new Dictionary<string, object>
			{
				{ "IsSiteAdmin", text },
				{ "WebTemplateId", value }
			}, (string)null);
		}
		return val;
	}

	public void AddUserToGroup(string strGroupName, string strUserName, string strUserLoginName, string strUserEmail, string strUserNotes)
	{
		base.Web.SiteGroups[strGroupName].AddUser(strUserLoginName, strUserEmail, strUserName, strUserNotes);
	}

	public void AddUserCollectionToGroup(string strGroupName, string xeUsersInfoXml)
	{
		Globals.FilterBlank(xeUsersInfoXml);
		int iArraySize = 100;
		XmlTextReader reader = null;
		Globals.GetUserInfoArrayFromXML(ref reader, xeUsersInfoXml, "Users", "User", ref iArraySize, out var Array);
		SPUserInfo[] array = (SPUserInfo[])(object)new SPUserInfo[iArraySize];
		System.Array.Copy(Array, array, iArraySize);
		base.Web.SiteGroups[strGroupName].Users.AddCollection(array);
	}

	public void AddUserToRole(string strRoleName, string strUserName, string strUserLoginName, string strUserEmail, string strUserNotes)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		SPRoleDefinition val = base.Web.RoleDefinitions[strRoleName];
		SPRoleAssignment val2 = new SPRoleAssignment(strUserLoginName, strUserEmail, strUserName, strUserNotes);
		val2.RoleDefinitionBindings.Add(val);
		((SPSecurableObject)base.Web).RoleAssignments.Add(val2);
	}

	public void AddUserCollectionToRole(string strRoleName, string xeUsersInfoXml)
	{
		Globals.FilterBlank(xeUsersInfoXml);
		SPWeb web = base.Web;
		int iArraySize = 100;
		XmlTextReader reader = null;
		Globals.GetUserInfoArrayFromXML(ref reader, xeUsersInfoXml, "Users", "User", ref iArraySize, out var Array);
		SPUserInfo[] array = (SPUserInfo[])(object)new SPUserInfo[iArraySize];
		System.Array.Copy(Array, array, iArraySize);
		web.Roles[strRoleName].Users.AddCollection(array);
	}

	public void UpdateUserInfo(string strUserLoginName, string strUserName, string strUserEmail, string strUserNotes)
	{
		SPUser val = base.Web.SiteUsers[strUserLoginName];
		((SPPrincipal)val).Name = strUserName;
		val.Email = strUserEmail;
		val.Notes = strUserNotes;
		val.Update();
	}

	public void RemoveUserFromSite(string strUserLoginName)
	{
		base.Web.SiteUsers.Remove(strUserLoginName);
	}

	public void RemoveUserCollectionFromSite(string xeUserLoginNamesXml)
	{
		Globals.FilterBlank(xeUserLoginNamesXml);
		int iArraySize = 100;
		XmlTextReader reader = null;
		Globals.GetStringArrayFromXML(ref reader, xeUserLoginNamesXml, "Users", "User", "LoginName", ref iArraySize, out var Array);
		string[] array = new string[iArraySize];
		System.Array.Copy(Array, array, iArraySize);
		base.Web.SiteUsers.RemoveCollection(array);
	}

	public void RemoveUserFromWeb(string strUserLoginName)
	{
		SPWeb web = base.Web;
		web.Users.Remove(strUserLoginName);
	}

	public void RemoveUserFromGroup(string strGroupName, string strUserLoginName)
	{
		base.Web.SiteGroups[strGroupName].Users.Remove(strUserLoginName);
	}

	public void RemoveUserCollectionFromGroup(string strGroupName, string xeUserLoginNamesXml)
	{
		Globals.FilterBlank(xeUserLoginNamesXml);
		int iArraySize = 100;
		XmlTextReader reader = null;
		Globals.GetStringArrayFromXML(ref reader, xeUserLoginNamesXml, "Users", "User", "LoginName", ref iArraySize, out var Array);
		string[] array = new string[iArraySize];
		System.Array.Copy(Array, array, iArraySize);
		base.Web.SiteGroups[strGroupName].Users.RemoveCollection(array);
	}

	public void RemoveUserFromRole(string strRoleName, string strUserLoginName)
	{
		SPWeb web = base.Web;
		web.Roles[strRoleName].Users.Remove(strUserLoginName);
	}

	public void RemoveUserCollectionFromRole(string strRoleName, string xeUserLoginNamesXml)
	{
		Globals.FilterBlank(xeUserLoginNamesXml);
		SPWeb web = base.Web;
		int iArraySize = 100;
		XmlTextReader reader = null;
		Globals.GetStringArrayFromXML(ref reader, xeUserLoginNamesXml, "Users", "User", "LoginName", ref iArraySize, out var Array);
		string[] array = new string[iArraySize];
		System.Array.Copy(Array, array, iArraySize);
		web.Roles[strRoleName].Users.RemoveCollection(array);
	}

	public SPChunkedStringBuffer GetGroupCollectionFromSite()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetGroupCollectionFromSite");
			base.Web.SiteGroups.GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetGroupCollectionFromWeb()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetGroupCollectionFromWeb");
			base.Web.Groups.GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetGroupCollectionFromRole(string strRoleName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetGroupCollectionFromRole");
			base.Web.Roles[strRoleName].Groups.GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetGroupCollectionFromUser(string strUserLoginName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetGroupCollectionFromUser");
			base.Web.SiteUsers[strUserLoginName].Groups.GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetGroupCollection(string xeGroupNamesXml)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		Globals.FilterBlank(xeGroupNamesXml);
		int iArraySize = 100;
		XmlTextReader reader = null;
		Globals.GetStringArrayFromXML(ref reader, xeGroupNamesXml, "Groups", "Group", "GroupName", ref iArraySize, out var Array);
		string[] array = new string[iArraySize];
		System.Array.Copy(Array, array, iArraySize);
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetGroupCollection");
			base.Web.SiteGroups.GetCollection(array).GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetGroupInfo(string strGroupName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetGroupInfo");
			base.Web.SiteGroups[strGroupName].GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public void AddGroup(string strGroupName, string strOwnerIdentifier, string strOwnerType, string strDefaultUserLoginName, string strDescription)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		SPMember val = null;
		val = (SPMember)(strOwnerType.ToLower(CultureInfo.InvariantCulture) switch
		{
			"user" => base.Web.SiteUsers[strOwnerIdentifier], 
			"group" => base.Web.SiteGroups[strOwnerIdentifier], 
			_ => throw new SPException(SPResource.GetString("SoapXmlOwnerTypeError2", new object[1] { "ownerType" })), 
		});
		SPUser val2 = (SPUser)((!(strOwnerType.ToLower(CultureInfo.InvariantCulture) == "user") || string.Compare(strOwnerIdentifier, strDefaultUserLoginName, ignoreCase: true, base.Web.Locale) != 0) ? ((object)base.Web.SiteUsers[strDefaultUserLoginName]) : ((object)(SPUser)val));
		base.Web.SiteGroups.Add(strGroupName, val, val2, strDescription);
	}

	public void AddGroupToRole(string strRoleName, string strGroupName)
	{
		base.Web.Roles[strRoleName].AddGroup(base.Web.SiteGroups[strGroupName]);
	}

	public void UpdateGroupInfo(string strOldGroupName, string strGroupName, string strOwnerIdentifier, string strOwnerType, string strDescription)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		SPMember val = null;
		val = (SPMember)(strOwnerType.ToLower(CultureInfo.InvariantCulture) switch
		{
			"user" => base.Web.SiteUsers[strOwnerIdentifier], 
			"group" => base.Web.SiteGroups[strOwnerIdentifier], 
			_ => throw new SPException(SPResource.GetString("SoapXmlOwnerTypeError2", new object[1] { "ownerType" })), 
		});
		SPGroup val2 = base.Web.SiteGroups[strOldGroupName];
		((SPPrincipal)val2).Name = strGroupName;
		val2.Owner = val;
		val2.Description = strDescription;
		val2.Update();
	}

	public void RemoveGroup(string strGroupName)
	{
		base.Web.SiteGroups.Remove(strGroupName);
	}

	public void RemoveGroupFromRole(string strRoleName, string strGroupName)
	{
		base.Web.Roles[strRoleName].RemoveGroup(base.Web.SiteGroups[strGroupName]);
	}

	public SPChunkedStringBuffer GetRoleCollectionFromWeb()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetRoleCollectionFromWeb");
			base.Web.Roles.GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetRoleCollectionFromGroup(string strGroupName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetRoleCollectionFromGroup");
			((SPPrincipal)base.Web.Groups[strGroupName]).Roles.GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetRoleCollectionFromUser(string strUserLoginName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetRoleCollectionFromUser");
			((SPPrincipal)base.Web.Users[strUserLoginName]).Roles.GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetRoleCollection(string xeRoleNamesXml)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		Globals.FilterBlank(xeRoleNamesXml);
		int iArraySize = 100;
		XmlTextReader reader = null;
		Globals.GetStringArrayFromXML(ref reader, xeRoleNamesXml, "Roles", "Role", "RoleName", ref iArraySize, out var Array);
		string[] array = new string[iArraySize];
		System.Array.Copy(Array, array, iArraySize);
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetRoleCollection");
			base.Web.Roles.GetCollection(array).GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetRoleInfo(string strRoleName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetRoleInfo");
			base.Web.Roles[strRoleName].GetXml((XmlTextWriter)(object)val2);
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public void AddRole(string strRoleName, string strDescription, int permissionMask)
	{
		AddRoleDef(strRoleName, strDescription, (ulong)permissionMask);
	}

	public void AddRoleDef(string strRoleName, string strDescription, ulong permissionMask)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPRoleDefinition val = new SPRoleDefinition();
		val.Name = strRoleName;
		val.Description = strDescription;
		val.BasePermissions = (SPBasePermissions)permissionMask;
		base.Web.RoleDefinitions.Add(val);
	}

	public void UpdateRoleInfo(string strOldRoleName, string strRoleName, string strDescription, int permissionMask)
	{
		UpdateRoleDefInfo(strOldRoleName, strRoleName, strDescription, (ulong)permissionMask);
	}

	public void UpdateRoleDefInfo(string strOldRoleName, string strRoleName, string strDescription, ulong permissionMask)
	{
		SPRoleDefinition val = base.Web.RoleDefinitions[strOldRoleName];
		val.Name = strRoleName;
		val.Description = strDescription;
		val.BasePermissions = (SPBasePermissions)permissionMask;
		val.Update();
	}

	public void RemoveRole(string strRoleName)
	{
		SPWeb web = base.Web;
		web.RoleDefinitions.Delete(strRoleName);
	}

	public SPChunkedStringBuffer GetUserLoginFromEmail(string xeEmailXml)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		Globals.FilterBlank(xeEmailXml);
		int iArraySize = 100;
		XmlTextReader reader = null;
		((SPSecurableObject)base.Web).CheckPermissions((SPBasePermissions)4611686018427387904L);
		Globals.GetStringArrayFromXML(ref reader, xeEmailXml, "Users", "User", "Email", ref iArraySize, out var Array);
		string[] array = new string[iArraySize];
		System.Array.Copy(Array, array, iArraySize);
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("GetUserLoginFromEmail");
			string[] array2 = array;
			foreach (string text in array2)
			{
				string value = "";
				string value2 = "";
				string value3 = "";
				bool flag = false;
				SPPrincipalInfo val3 = SPUtility.ResolvePrincipal(base.Web, text, (SPPrincipalType)1, (SPPrincipalSource)15, (SPUserCollection)null, false);
				if (val3 != null)
				{
					flag = val3.PrincipalId > 0;
					value = val3.Email;
					value2 = val3.LoginName;
					value3 = val3.DisplayName;
				}
				((XmlWriter)(object)val2).WriteStartElement("User");
				((XmlWriter)(object)val2).WriteAttributeString("Login", value2);
				((XmlWriter)(object)val2).WriteAttributeString("Email", value);
				((XmlWriter)(object)val2).WriteAttributeString("DisplayName", value3);
				((XmlWriter)(object)val2).WriteAttributeString("SiteUser", flag ? "1" : "0");
				((XmlWriter)(object)val2).WriteEndElement();
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetRolesAndPermissionsForCurrentUser()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected I8, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected I8, but got Unknown
		SPWeb web = base.Web;
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("RolesAndPermissions");
			((XmlWriter)(object)val2).WriteStartElement("Permissions");
			((XmlWriter)(object)val2).WriteAttributeString("Value", new decimal((ulong)(long)((SPSecurableObject)web).EffectiveBasePermissions).ToString(CultureInfo.InvariantCulture));
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).WriteStartElement("Roles");
			for (int i = 0; i < ((SPBaseCollection)((SPSecurableObject)web).AllRolesForCurrentUser).Count; i++)
			{
				((XmlWriter)(object)val2).WriteStartElement("Role");
				((XmlWriter)(object)val2).WriteAttributeString("ID", ((SPSecurableObject)web).AllRolesForCurrentUser[i].Id.ToString(CultureInfo.InvariantCulture));
				((XmlWriter)(object)val2).WriteAttributeString("Name", ((SPSecurableObject)web).AllRolesForCurrentUser[i].Name);
				((XmlWriter)(object)val2).WriteAttributeString("Description", ((SPSecurableObject)web).AllRolesForCurrentUser[i].Description);
				((XmlWriter)(object)val2).WriteAttributeString("Hidden", ((SPSecurableObject)web).AllRolesForCurrentUser[i].Hidden.ToString());
				((XmlWriter)(object)val2).WriteAttributeString("Type", ((object)((SPSecurableObject)web).AllRolesForCurrentUser[i].Type).ToString());
				((XmlWriter)(object)val2).WriteAttributeString("BasePermissions", new decimal((ulong)(long)((SPSecurableObject)web).AllRolesForCurrentUser[i].BasePermissions).ToString(CultureInfo.InvariantCulture));
				((XmlWriter)(object)val2).WriteEndElement();
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SPChunkedStringBuffer GetRolesAndPermissionsForSite()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected I8, but got Unknown
		SPWeb web = base.Web;
		SPChunkedStringBuffer val = new SPChunkedStringBuffer();
		SPXmlTextWriter val2 = new SPXmlTextWriter(val);
		try
		{
			((XmlWriter)(object)val2).WriteStartElement("Roles");
			for (int i = 0; i < ((SPBaseCollection)web.RoleDefinitions).Count; i++)
			{
				((XmlWriter)(object)val2).WriteStartElement("Role");
				((XmlWriter)(object)val2).WriteAttributeString("ID", web.RoleDefinitions[i].Id.ToString(CultureInfo.InvariantCulture));
				((XmlWriter)(object)val2).WriteAttributeString("Name", web.RoleDefinitions[i].Name);
				((XmlWriter)(object)val2).WriteAttributeString("Description", web.RoleDefinitions[i].Description);
				((XmlWriter)(object)val2).WriteAttributeString("Hidden", web.RoleDefinitions[i].Hidden.ToString());
				((XmlWriter)(object)val2).WriteAttributeString("Type", ((object)web.RoleDefinitions[i].Type).ToString());
				((XmlWriter)(object)val2).WriteAttributeString("BasePermissions", new decimal((ulong)(long)web.RoleDefinitions[i].BasePermissions).ToString(CultureInfo.InvariantCulture));
				((XmlWriter)(object)val2).WriteEndElement();
			}
			((XmlWriter)(object)val2).WriteEndElement();
			((XmlWriter)(object)val2).Flush();
			return val;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}
}
