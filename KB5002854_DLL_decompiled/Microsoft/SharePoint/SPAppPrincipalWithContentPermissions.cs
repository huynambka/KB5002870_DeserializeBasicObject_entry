using System;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.AppManagement;

namespace Microsoft.SharePoint;

internal class SPAppPrincipalWithContentPermissions
{
	private SPAppPrincipalInfo m_appPrincipal;

	private ReadOnlyCollection<SPAppPrincipalScopedPermission> m_perms;

	internal SPAppPrincipalInfo AppPrincipal => m_appPrincipal;

	public ReadOnlyCollection<SPAppPrincipalScopedPermission> Permissions => m_perms;

	internal SPAppPrincipalWithContentPermissions(SPAppPrincipalInfo appPrincipal, ReadOnlyCollection<SPAppPrincipalScopedPermission> perms)
	{
		if (appPrincipal == null)
		{
			throw new ArgumentNullException("appPrincipal");
		}
		if (perms == null)
		{
			throw new ArgumentNullException("perms");
		}
		m_appPrincipal = appPrincipal;
		m_perms = perms;
	}
}
