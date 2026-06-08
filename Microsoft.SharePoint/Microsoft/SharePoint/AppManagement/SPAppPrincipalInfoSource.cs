using System;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x0200388F RID: 14479
	[Flags]
	internal enum SPAppPrincipalInfoSource
	{
		// Token: 0x0401B04E RID: 110670
		None = 0,
		// Token: 0x0401B04F RID: 110671
		AppManagementDatabase = 1,
		// Token: 0x0401B050 RID: 110672
		ContentDatabase = 2,
		// Token: 0x0401B051 RID: 110673
		AzureConrolService = 4
	}
}
