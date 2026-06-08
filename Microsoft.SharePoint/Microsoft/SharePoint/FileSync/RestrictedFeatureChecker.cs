using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003497 RID: 13463
	internal interface RestrictedFeatureChecker
	{
		// Token: 0x0601F669 RID: 128617
		bool IsFeatureActive(SPList list, SyncClientInfo clientInfo);

		// Token: 0x1700A1EE RID: 41454
		// (get) Token: 0x0601F66A RID: 128618
		SyncRestrictedFeatureCheckType Type { get; }

		// Token: 0x1700A1EF RID: 41455
		// (get) Token: 0x0601F66B RID: 128619
		Exception Exception { get; }

		// Token: 0x1700A1F0 RID: 41456
		// (get) Token: 0x0601F66C RID: 128620
		Exception MacBetaClientException { get; }
	}
}
