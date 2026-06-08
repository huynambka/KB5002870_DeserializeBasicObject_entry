using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x02003893 RID: 14483
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAppPrincipalWithTenantPermissions
	{
		// Token: 0x06021877 RID: 137335 RVA: 0x00BB1478 File Offset: 0x00BAF678
		internal SPAppPrincipalWithTenantPermissions(SPAppPrincipalInfo appPrincipal, SPAppPrincipalInstallationMetadata installationMetadata, ReadOnlyCollection<SPAppPrincipalTenantPermissionInfo> perms, bool grantPermissionToCurrentWeb)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			if (installationMetadata == null)
			{
				throw new ArgumentNullException("installationMetadata");
			}
			if (perms == null)
			{
				throw new ArgumentNullException("perms");
			}
			this.AppPrincipal = appPrincipal;
			this.InstallationMetadata = installationMetadata;
			this.Permissions = perms;
			if (grantPermissionToCurrentWeb)
			{
				this.PermissionForCurrentWeb = SPAppPrincipalPermissionKind.Guest;
				return;
			}
			this.PermissionForCurrentWeb = SPAppPrincipalPermissionKind.None;
		}

		// Token: 0x1700A8AF RID: 43183
		// (get) Token: 0x06021878 RID: 137336 RVA: 0x00BB14DD File Offset: 0x00BAF6DD
		// (set) Token: 0x06021879 RID: 137337 RVA: 0x00BB14E5 File Offset: 0x00BAF6E5
		internal SPAppPrincipalInfo AppPrincipal { get; private set; }

		// Token: 0x1700A8B0 RID: 43184
		// (get) Token: 0x0602187A RID: 137338 RVA: 0x00BB14EE File Offset: 0x00BAF6EE
		// (set) Token: 0x0602187B RID: 137339 RVA: 0x00BB14F6 File Offset: 0x00BAF6F6
		internal SPAppPrincipalInstallationMetadata InstallationMetadata { get; private set; }

		// Token: 0x1700A8B1 RID: 43185
		// (get) Token: 0x0602187C RID: 137340 RVA: 0x00BB14FF File Offset: 0x00BAF6FF
		// (set) Token: 0x0602187D RID: 137341 RVA: 0x00BB1507 File Offset: 0x00BAF707
		public ReadOnlyCollection<SPAppPrincipalTenantPermissionInfo> Permissions { get; private set; }

		// Token: 0x1700A8B2 RID: 43186
		// (get) Token: 0x0602187E RID: 137342 RVA: 0x00BB1510 File Offset: 0x00BAF710
		// (set) Token: 0x0602187F RID: 137343 RVA: 0x00BB1518 File Offset: 0x00BAF718
		internal Guid? AppInstanceId { get; set; }

		// Token: 0x1700A8B3 RID: 43187
		// (get) Token: 0x06021880 RID: 137344 RVA: 0x00BB1521 File Offset: 0x00BAF721
		// (set) Token: 0x06021881 RID: 137345 RVA: 0x00BB1529 File Offset: 0x00BAF729
		internal string DeploymentData { get; set; }

		// Token: 0x1700A8B4 RID: 43188
		// (get) Token: 0x06021882 RID: 137346 RVA: 0x00BB1532 File Offset: 0x00BAF732
		// (set) Token: 0x06021883 RID: 137347 RVA: 0x00BB153A File Offset: 0x00BAF73A
		public bool HasFullControl { get; internal set; }

		// Token: 0x1700A8B5 RID: 43189
		// (get) Token: 0x06021884 RID: 137348 RVA: 0x00BB1543 File Offset: 0x00BAF743
		// (set) Token: 0x06021885 RID: 137349 RVA: 0x00BB154B File Offset: 0x00BAF74B
		internal SPAppPrincipalPermissionKind PermissionForCurrentWeb { get; private set; }
	}
}
