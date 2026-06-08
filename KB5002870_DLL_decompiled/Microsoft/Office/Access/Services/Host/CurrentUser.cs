using System;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Host;

internal class CurrentUser
{
	private RequestUser m_requestUser;

	public string Email => m_requestUser.Email;

	public string Name => m_requestUser.Name;

	public bool IsAuthenticated => m_requestUser.IsAuthenticated;

	public CurrentUser(RequestUser requestUser)
	{
		m_requestUser = requestUser;
	}

	public UserRole GetRole(Application application)
	{
		if (!IsAuthenticated)
		{
			return GetAnonymousRole(application);
		}
		return GetAuthenticatedRole();
	}

	internal bool HasPrivileges(Application application, UserPrivileges privileges)
	{
		UserRole role = GetRole(application);
		bool flag = (PermissionsForRole(role) & privileges) == privileges;
		ULS.SendTraceTag(267473u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "{0} user is in role '{1}', which {2} '{3}' privileges.", IsAuthenticated ? "Authenticated" : "Anonymous", role, flag ? "has" : "does NOT have", privileges);
		return flag;
	}

	internal void VerifyPrivileges(Application application, UserPrivileges privileges)
	{
		if (!HasPrivileges(application, privileges))
		{
			ULS.SendTraceTag(267474u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "Permission denied! The current user does not have '{0}' privileges or belongs to a role that cannot perform the operation. The user belongs to the '{1}' role.", privileges, GetRole(application));
			throw new UnauthorizedAccessException();
		}
	}

	protected static UserPrivileges PermissionsForRole(UserRole role)
	{
		return role switch
		{
			UserRole.Reader => UserPrivileges.Read, 
			UserRole.Writer => UserPrivileges.Write | UserPrivileges.Read, 
			UserRole.Author => UserPrivileges.Write | UserPrivileges.Read | UserPrivileges.Author, 
			_ => UserPrivileges.None, 
		};
	}

	protected UserRole GetAuthenticatedRole()
	{
		return m_requestUser.AuthenticatedRole;
	}

	private static UserRole GetAnonymousRole(Application application)
	{
		return application.AnonymousAccessMode switch
		{
			AnonymousAccessMode.ReadOnly => UserRole.Reader, 
			_ => UserRole.Unauthorized, 
		};
	}
}
