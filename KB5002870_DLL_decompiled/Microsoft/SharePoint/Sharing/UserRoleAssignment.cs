using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(ServerTypeId = "{74485063-E2B5-424B-950C-4B62E816E31F}", ValueObject = true)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class UserRoleAssignment
{
	private string m_UserId;

	private Role m_Role;

	[ClientCallable]
	public string UserId
	{
		get
		{
			return m_UserId;
		}
		set
		{
			m_UserId = value;
		}
	}

	[ClientCallable]
	public Role Role
	{
		get
		{
			return m_Role;
		}
		set
		{
			m_Role = value;
		}
	}

	[ClientCallable]
	public UserRoleAssignment()
	{
		m_UserId = string.Empty;
		m_Role = Role.None;
	}

	public UserRoleAssignment(string user, Role role)
	{
		m_UserId = user;
		m_Role = role;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is UserRoleAssignment userRoleAssignment))
		{
			return false;
		}
		if (m_Role == userRoleAssignment.Role)
		{
			return m_UserId == userRoleAssignment.UserId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
