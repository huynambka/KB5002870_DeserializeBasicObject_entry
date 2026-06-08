using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x02003892 RID: 14482
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAppPrincipalTenantPermissionInfo
	{
		// Token: 0x0602186A RID: 137322 RVA: 0x00BB13A8 File Offset: 0x00BAF5A8
		internal SPAppPrincipalTenantPermissionInfo(SPAppPrincipalInfo appPrincipal, Guid providerTypeId)
		{
			if (appPrincipal == null)
			{
				throw new ArgumentNullException("appPrincipal");
			}
			this.AppPrincipal = appPrincipal;
			this.ProviderTypeId = providerTypeId;
		}

		// Token: 0x1700A8AA RID: 43178
		// (get) Token: 0x0602186B RID: 137323 RVA: 0x00BB13CC File Offset: 0x00BAF5CC
		// (set) Token: 0x0602186C RID: 137324 RVA: 0x00BB13D4 File Offset: 0x00BAF5D4
		internal SPAppPrincipalInfo AppPrincipal { get; private set; }

		// Token: 0x1700A8AB RID: 43179
		// (get) Token: 0x0602186D RID: 137325 RVA: 0x00BB13DD File Offset: 0x00BAF5DD
		// (set) Token: 0x0602186E RID: 137326 RVA: 0x00BB13E5 File Offset: 0x00BAF5E5
		public Guid ProviderTypeId { get; private set; }

		// Token: 0x1700A8AC RID: 43180
		// (get) Token: 0x0602186F RID: 137327 RVA: 0x00BB13EE File Offset: 0x00BAF5EE
		// (set) Token: 0x06021870 RID: 137328 RVA: 0x00BB13F6 File Offset: 0x00BAF5F6
		internal byte[] Perm { get; set; }

		// Token: 0x1700A8AD RID: 43181
		// (get) Token: 0x06021871 RID: 137329 RVA: 0x00BB13FF File Offset: 0x00BAF5FF
		// (set) Token: 0x06021872 RID: 137330 RVA: 0x00BB1407 File Offset: 0x00BAF607
		internal DateTime? Created { get; set; }

		// Token: 0x06021873 RID: 137331 RVA: 0x00BB1410 File Offset: 0x00BAF610
		public byte[] GetPermBinary()
		{
			if (this.Perm == null)
			{
				return null;
			}
			byte[] array = new byte[this.Perm.Length];
			Buffer.BlockCopy(this.Perm, 0, array, 0, this.Perm.Length);
			return array;
		}

		// Token: 0x06021874 RID: 137332 RVA: 0x00BB144C File Offset: 0x00BAF64C
		internal string GetPermBase64String()
		{
			if (this.Perm == null)
			{
				return string.Empty;
			}
			return Convert.ToBase64String(this.Perm);
		}

		// Token: 0x1700A8AE RID: 43182
		// (get) Token: 0x06021875 RID: 137333 RVA: 0x00BB1467 File Offset: 0x00BAF667
		// (set) Token: 0x06021876 RID: 137334 RVA: 0x00BB146F File Offset: 0x00BAF66F
		internal int? Version { get; set; }
	}
}
