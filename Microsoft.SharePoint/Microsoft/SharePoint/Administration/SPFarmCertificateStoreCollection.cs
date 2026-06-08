using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000799 RID: 1945
	internal sealed class SPFarmCertificateStoreCollection : SPPersistedTypeCollection<SPCertificateStore>
	{
		// Token: 0x06004B9E RID: 19358 RVA: 0x0024CF01 File Offset: 0x0024B101
		internal SPFarmCertificateStoreCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
