using System;

namespace Microsoft.SharePoint.Administration;

public class SPBdcConnectionPermissionsManager
{
	private SPWeb m_web;

	public SPBdcConnectionPermissionsManager(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		m_web = web;
	}

	public string[] GetAppPermissions(string appIdentifier)
	{
		if (string.IsNullOrEmpty(appIdentifier))
		{
			throw new ArgumentNullException("appIdentifier");
		}
		return SPBdcConnectionAppPermissionProvider.GetAppPermissions(SPServiceContext.GetContext(m_web.Site), appIdentifier, new Guid("387db76f-037d-489b-b8f7-905ccf8adb9c"));
	}

	public void GrantAppPermissions(string appIdentifier, string connectionName)
	{
		if (string.IsNullOrEmpty(appIdentifier))
		{
			throw new ArgumentNullException("appIdentifier");
		}
		if (string.IsNullOrEmpty(connectionName))
		{
			throw new ArgumentNullException("connectionName");
		}
		SPBdcConnectionAppPermissionProvider.GrantAppPermissions(m_web, appIdentifier, connectionName, new Guid("387db76f-037d-489b-b8f7-905ccf8adb9c"));
	}

	public void RemoveAppPermissions(string appIdentifier)
	{
		if (string.IsNullOrEmpty(appIdentifier))
		{
			throw new ArgumentNullException("appIdentifier");
		}
		AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(m_web);
		appRegistrationAdmin.RemoveAppPermission(appIdentifier, new Guid("387db76f-037d-489b-b8f7-905ccf8adb9c"));
	}
}
