using System;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x02003896 RID: 14486
	[Flags]
	internal enum RedirectUriValidationOptions
	{
		// Token: 0x0401B07A RID: 110714
		None = 0,
		// Token: 0x0401B07B RID: 110715
		AllowHttp = 1,
		// Token: 0x0401B07C RID: 110716
		AllowHttps = 2,
		// Token: 0x0401B07D RID: 110717
		AllowAnyScheme = 3
	}
}
