using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000736 RID: 1846
	internal class SPAppPermissionRequestXmlAppInfo
	{
		// Token: 0x170013B9 RID: 5049
		// (get) Token: 0x06004829 RID: 18473 RVA: 0x00237AA4 File Offset: 0x00235CA4
		// (set) Token: 0x0600482A RID: 18474 RVA: 0x00237AAC File Offset: 0x00235CAC
		public string AppPrincipal { get; set; }

		// Token: 0x170013BA RID: 5050
		// (get) Token: 0x0600482B RID: 18475 RVA: 0x00237AB5 File Offset: 0x00235CB5
		// (set) Token: 0x0600482C RID: 18476 RVA: 0x00237ABD File Offset: 0x00235CBD
		public bool AllowAppOnlyPolicy { get; set; }

		// Token: 0x170013BB RID: 5051
		// (get) Token: 0x0600482D RID: 18477 RVA: 0x00237AC6 File Offset: 0x00235CC6
		internal bool InternalAppPrincipal
		{
			get
			{
				return this.AppPrincipalCreatioinInfo != null && this.AppPrincipalCreatioinInfo.InternalAppPrincipal;
			}
		}

		// Token: 0x170013BC RID: 5052
		// (get) Token: 0x0600482E RID: 18478 RVA: 0x00237ADD File Offset: 0x00235CDD
		internal List<string> EndpointAuthorities
		{
			get
			{
				if (this.AppPrincipalCreatioinInfo != null)
				{
					return this.AppPrincipalCreatioinInfo.EndpointAuthorities;
				}
				return new List<string>();
			}
		}

		// Token: 0x170013BD RID: 5053
		// (get) Token: 0x0600482F RID: 18479 RVA: 0x00237AF8 File Offset: 0x00235CF8
		internal string RedirectUrl
		{
			get
			{
				if (this.AppPrincipalCreatioinInfo != null)
				{
					return this.AppPrincipalCreatioinInfo.RedirectUrl;
				}
				return null;
			}
		}

		// Token: 0x170013BE RID: 5054
		// (get) Token: 0x06004830 RID: 18480 RVA: 0x00237B0F File Offset: 0x00235D0F
		internal string AppSecret
		{
			get
			{
				if (this.AppPrincipalCreatioinInfo != null)
				{
					return this.AppPrincipalCreatioinInfo.AppSecret;
				}
				return null;
			}
		}

		// Token: 0x170013BF RID: 5055
		// (get) Token: 0x06004831 RID: 18481 RVA: 0x00237B26 File Offset: 0x00235D26
		internal bool AutoDeployed
		{
			get
			{
				return this.AppPrincipalCreatioinInfo != null && this.AppPrincipalCreatioinInfo.AutoDeployed;
			}
		}

		// Token: 0x170013C0 RID: 5056
		// (get) Token: 0x06004832 RID: 18482 RVA: 0x00237B3D File Offset: 0x00235D3D
		// (set) Token: 0x06004833 RID: 18483 RVA: 0x00237B45 File Offset: 0x00235D45
		public SPAppPermissionRequestPrincipalCreationInfo AppPrincipalCreatioinInfo { get; set; }
	}
}
