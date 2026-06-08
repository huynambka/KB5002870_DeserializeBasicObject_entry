using System;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02002F61 RID: 12129
	internal interface IConnectionRedirectBlocker
	{
		// Token: 0x0601D68B RID: 120459
		void DisallowRedirect(Uri uri);

		// Token: 0x0601D68C RID: 120460
		void AllowRedirect(Uri uri);
	}
}
