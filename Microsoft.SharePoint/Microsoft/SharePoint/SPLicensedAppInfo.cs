using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020038C2 RID: 14530
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPLicensedAppInfo
	{
		// Token: 0x06021AA5 RID: 137893 RVA: 0x00BBD948 File Offset: 0x00BBBB48
		internal SPLicensedAppInfo(string appName, Guid tenantId, Guid productId)
		{
			this.AppName = appName;
			this.TenantId = tenantId;
			this.ProductId = productId;
		}

		// Token: 0x06021AA6 RID: 137894 RVA: 0x00BBD965 File Offset: 0x00BBBB65
		internal SPLicensedAppInfo(string appName, Guid tenantId, Guid productId, Uri iconUrl, string providerName)
		{
			this.AppName = appName;
			this.TenantId = tenantId;
			this.ProductId = productId;
			this.IconUrl = iconUrl;
			this.ProviderName = providerName;
		}

		// Token: 0x1700A91C RID: 43292
		// (get) Token: 0x06021AA7 RID: 137895 RVA: 0x00BBD992 File Offset: 0x00BBBB92
		// (set) Token: 0x06021AA8 RID: 137896 RVA: 0x00BBD99A File Offset: 0x00BBBB9A
		internal Guid TenantId { get; private set; }

		// Token: 0x1700A91D RID: 43293
		// (get) Token: 0x06021AA9 RID: 137897 RVA: 0x00BBD9A3 File Offset: 0x00BBBBA3
		// (set) Token: 0x06021AAA RID: 137898 RVA: 0x00BBD9AB File Offset: 0x00BBBBAB
		internal Guid ProductId { get; private set; }

		// Token: 0x1700A91E RID: 43294
		// (get) Token: 0x06021AAB RID: 137899 RVA: 0x00BBD9B4 File Offset: 0x00BBBBB4
		// (set) Token: 0x06021AAC RID: 137900 RVA: 0x00BBD9BC File Offset: 0x00BBBBBC
		internal string AppName { get; private set; }

		// Token: 0x1700A91F RID: 43295
		// (get) Token: 0x06021AAD RID: 137901 RVA: 0x00BBD9C5 File Offset: 0x00BBBBC5
		// (set) Token: 0x06021AAE RID: 137902 RVA: 0x00BBD9CD File Offset: 0x00BBBBCD
		internal Uri IconUrl { get; private set; }

		// Token: 0x1700A920 RID: 43296
		// (get) Token: 0x06021AAF RID: 137903 RVA: 0x00BBD9D6 File Offset: 0x00BBBBD6
		// (set) Token: 0x06021AB0 RID: 137904 RVA: 0x00BBD9DE File Offset: 0x00BBBBDE
		internal string ProviderName { get; private set; }
	}
}
