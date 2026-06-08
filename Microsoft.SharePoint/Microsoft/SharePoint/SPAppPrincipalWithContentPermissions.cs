using System;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.AppManagement;

namespace Microsoft.SharePoint
{
	// Token: 0x0200127B RID: 4731
	internal class SPAppPrincipalWithContentPermissions
	{
		// Token: 0x0600BB47 RID: 47943 RVA: 0x004BEFED File Offset: 0x004BD1ED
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
			this.m_appPrincipal = appPrincipal;
			this.m_perms = perms;
		}

		// Token: 0x170037F6 RID: 14326
		// (get) Token: 0x0600BB48 RID: 47944 RVA: 0x004BF01F File Offset: 0x004BD21F
		internal SPAppPrincipalInfo AppPrincipal
		{
			get
			{
				return this.m_appPrincipal;
			}
		}

		// Token: 0x170037F7 RID: 14327
		// (get) Token: 0x0600BB49 RID: 47945 RVA: 0x004BF027 File Offset: 0x004BD227
		public ReadOnlyCollection<SPAppPrincipalScopedPermission> Permissions
		{
			get
			{
				return this.m_perms;
			}
		}

		// Token: 0x04006E4E RID: 28238
		private SPAppPrincipalInfo m_appPrincipal;

		// Token: 0x04006E4F RID: 28239
		private ReadOnlyCollection<SPAppPrincipalScopedPermission> m_perms;
	}
}
