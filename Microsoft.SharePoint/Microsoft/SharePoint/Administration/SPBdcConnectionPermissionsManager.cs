using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200076A RID: 1898
	public class SPBdcConnectionPermissionsManager
	{
		// Token: 0x060049FF RID: 18943 RVA: 0x002429AC File Offset: 0x00240BAC
		public SPBdcConnectionPermissionsManager(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.m_web = web;
		}

		// Token: 0x06004A00 RID: 18944 RVA: 0x002429C9 File Offset: 0x00240BC9
		public string[] GetAppPermissions(string appIdentifier)
		{
			if (string.IsNullOrEmpty(appIdentifier))
			{
				throw new ArgumentNullException("appIdentifier");
			}
			return SPBdcConnectionAppPermissionProvider.GetAppPermissions(SPServiceContext.GetContext(this.m_web.Site), appIdentifier, new Guid("387db76f-037d-489b-b8f7-905ccf8adb9c"), true);
		}

		// Token: 0x06004A01 RID: 18945 RVA: 0x002429FF File Offset: 0x00240BFF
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
			SPBdcConnectionAppPermissionProvider.GrantAppPermissions(this.m_web, appIdentifier, connectionName, new Guid("387db76f-037d-489b-b8f7-905ccf8adb9c"));
		}

		// Token: 0x06004A02 RID: 18946 RVA: 0x00242A40 File Offset: 0x00240C40
		public void RemoveAppPermissions(string appIdentifier)
		{
			if (string.IsNullOrEmpty(appIdentifier))
			{
				throw new ArgumentNullException("appIdentifier");
			}
			AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(this.m_web);
			appRegistrationAdmin.RemoveAppPermission(appIdentifier, new Guid?(new Guid("387db76f-037d-489b-b8f7-905ccf8adb9c")));
		}

		// Token: 0x04002E13 RID: 11795
		private SPWeb m_web;
	}
}
