using System;

namespace Microsoft.SharePoint.Webhooks
{
	// Token: 0x02002445 RID: 9285
	internal enum SPWebhookNotificationStatus
	{
		// Token: 0x0400E972 RID: 59762
		Success,
		// Token: 0x0400E973 RID: 59763
		ErrorUnknown,
		// Token: 0x0400E974 RID: 59764
		ErrorException,
		// Token: 0x0400E975 RID: 59765
		ErrorWebException,
		// Token: 0x0400E976 RID: 59766
		ErrorRedirect,
		// Token: 0x0400E977 RID: 59767
		ErrorClientError,
		// Token: 0x0400E978 RID: 59768
		ErrorServerError,
		// Token: 0x0400E979 RID: 59769
		ErrorTimeout,
		// Token: 0x0400E97A RID: 59770
		ErrorNotFound,
		// Token: 0x0400E97B RID: 59771
		ErrorExpectedClientError
	}
}
