using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Services.MossHost;

internal class MossCurrentUser
{
	private SafeSPWeb m_web;

	private bool m_isAuthenticated;

	private string m_name;

	private string m_email;

	private string m_loginName;

	private UserRole m_userRole;

	public string Email => m_email;

	public string Name => m_name;

	public string LoginName => m_loginName;

	public bool IsAuthenticated => m_isAuthenticated;

	public MossCurrentUser(SafeSPWeb web)
	{
		m_web = web;
		m_isAuthenticated = m_web.CurrentUser != null;
		m_name = (m_isAuthenticated ? ((SPPrincipal)m_web.CurrentUser).Name : StringManager.GetString(StringManager.StringId.AnonymousUserName));
		m_email = (m_isAuthenticated ? m_web.CurrentUser.Email : null);
		m_loginName = (m_isAuthenticated ? ((SPPrincipal)m_web.CurrentUser).LoginName : StringManager.GetString(StringManager.StringId.AnonymousUserName));
		SetAuthenticatedRole();
	}

	public UserRole GetAuthenticatedRole()
	{
		return m_userRole;
	}

	private void SetAuthenticatedRole()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I8
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I8
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I8
		SPBasePermissions effectiveBasePermissions = m_web.EffectiveBasePermissions;
		ULS.SendTraceTag(403675u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Verbose, "User has {0} permissions assigned by SharePoint for this site.", effectiveBasePermissions);
		if ((long)(effectiveBasePermissions & 0x800) != 0)
		{
			m_userRole = UserRole.Author;
		}
		else if ((long)(effectiveBasePermissions & 6) != 0)
		{
			m_userRole = UserRole.Writer;
		}
		else if ((long)(effectiveBasePermissions & 0x20000) != 0)
		{
			m_userRole = UserRole.Reader;
		}
		else
		{
			m_userRole = UserRole.Unauthorized;
		}
	}
}
