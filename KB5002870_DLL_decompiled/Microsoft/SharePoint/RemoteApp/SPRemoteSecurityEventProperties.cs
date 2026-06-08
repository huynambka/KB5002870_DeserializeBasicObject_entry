using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp;

[DataContract(Name = "RemoteSecurityEventProperties", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SPRemoteSecurityEventProperties
{
	private string userDisplayNameField;

	private string userLoginNameField;

	private Guid webIdField;

	private string webFullUrlField;

	private string groupNameField;

	private int groupIdField;

	private int groupOwnerIdField;

	private int groupNewOwnerIdField;

	private int groupUserIdField;

	private string groupUserLoginNameField;

	private string roleDefinitionNameField;

	private ulong roleDefinitionPermissionsField;

	private int roleDefinitionIdField;

	private int objectTypeField;

	private string scopeUrlField;

	private int principalIdField;

	[DataMember]
	public string UserDisplayName
	{
		get
		{
			return userDisplayNameField;
		}
		internal set
		{
			userDisplayNameField = value;
		}
	}

	[DataMember]
	public string UserLoginName
	{
		get
		{
			return userLoginNameField;
		}
		internal set
		{
			userLoginNameField = value;
		}
	}

	[DataMember]
	public Guid WebId
	{
		get
		{
			return webIdField;
		}
		internal set
		{
			webIdField = value;
		}
	}

	[DataMember]
	public string WebFullUrl
	{
		get
		{
			return webFullUrlField;
		}
		internal set
		{
			webFullUrlField = value;
		}
	}

	[DataMember]
	public string GroupName
	{
		get
		{
			return groupNameField;
		}
		internal set
		{
			groupNameField = value;
		}
	}

	[DataMember]
	public int GroupId
	{
		get
		{
			return groupIdField;
		}
		internal set
		{
			groupIdField = value;
		}
	}

	[DataMember]
	public int GroupOwnerId
	{
		get
		{
			return groupOwnerIdField;
		}
		internal set
		{
			groupOwnerIdField = value;
		}
	}

	[DataMember]
	public int GroupNewOwnerId
	{
		get
		{
			return groupNewOwnerIdField;
		}
		internal set
		{
			groupNewOwnerIdField = value;
		}
	}

	[DataMember]
	public int GroupUserId
	{
		get
		{
			return groupUserIdField;
		}
		internal set
		{
			groupUserIdField = value;
		}
	}

	[DataMember]
	public string GroupUserLoginName
	{
		get
		{
			return groupUserLoginNameField;
		}
		internal set
		{
			groupUserLoginNameField = value;
		}
	}

	[DataMember]
	public string RoleDefinitionName
	{
		get
		{
			return roleDefinitionNameField;
		}
		internal set
		{
			roleDefinitionNameField = value;
		}
	}

	[DataMember]
	public ulong RoleDefinitionPermissions
	{
		get
		{
			return roleDefinitionPermissionsField;
		}
		internal set
		{
			roleDefinitionPermissionsField = value;
		}
	}

	[DataMember]
	public int RoleDefinitionId
	{
		get
		{
			return roleDefinitionIdField;
		}
		internal set
		{
			roleDefinitionIdField = value;
		}
	}

	[DataMember]
	public int ObjectType
	{
		get
		{
			return objectTypeField;
		}
		internal set
		{
			objectTypeField = value;
		}
	}

	[DataMember]
	public string ScopeUrl
	{
		get
		{
			return scopeUrlField;
		}
		internal set
		{
			scopeUrlField = value;
		}
	}

	[DataMember]
	public int PrincipalId
	{
		get
		{
			return principalIdField;
		}
		internal set
		{
			principalIdField = value;
		}
	}

	public SPRemoteSecurityEventProperties(SPSecurityEventProperties properties)
	{
		UserDisplayName = properties.UserDisplayName;
		UserLoginName = properties.UserLoginName;
		WebId = properties.WebId;
		WebFullUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.WebFullPath);
		GroupName = properties.GroupName;
		GroupId = properties.GroupId;
		GroupOwnerId = properties.GroupOwnerId;
		GroupNewOwnerId = properties.GroupNewOwnerId;
		GroupUserId = properties.GroupUserId;
		GroupUserLoginName = properties.GroupUserLoginName;
		RoleDefinitionName = properties.RoleDefinitionName;
		RoleDefinitionPermissions = (ulong)properties.RoleDefinitionPermissions;
		RoleDefinitionId = properties.RoleDefinitionId;
		ObjectType = (int)properties.ObjectType;
		ScopeUrl = SPResourcePath.GetDecodedUrlOrDefault(properties.ScopePath);
		PrincipalId = properties.PrincipalId;
	}
}
