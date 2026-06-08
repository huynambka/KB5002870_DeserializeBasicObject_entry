using System;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003403 RID: 13315
	internal interface ISyncRequestValidator
	{
		// Token: 0x0601F17F RID: 127359
		bool IsValid(SyncRequestContext context);

		// Token: 0x1700A05A RID: 41050
		// (get) Token: 0x0601F180 RID: 127360
		HttpStatusCode StatusCode { get; }

		// Token: 0x1700A05B RID: 41051
		// (get) Token: 0x0601F181 RID: 127361
		string ClientErrorCode { get; }

		// Token: 0x1700A05C RID: 41052
		// (get) Token: 0x0601F182 RID: 127362
		int MaxItemCount { get; }

		// Token: 0x1700A05D RID: 41053
		// (get) Token: 0x0601F183 RID: 127363
		int ItemDepth { get; }

		// Token: 0x1700A05E RID: 41054
		// (get) Token: 0x0601F184 RID: 127364
		int PageIndex { get; }

		// Token: 0x1700A05F RID: 41055
		// (get) Token: 0x0601F185 RID: 127365
		int PageSize { get; }

		// Token: 0x1700A060 RID: 41056
		// (get) Token: 0x0601F186 RID: 127366
		SyncView SyncViewType { get; }

		// Token: 0x1700A061 RID: 41057
		// (get) Token: 0x0601F187 RID: 127367
		string SyncToken { get; }

		// Token: 0x1700A062 RID: 41058
		// (get) Token: 0x0601F188 RID: 127368
		string SyncScopeID { get; }

		// Token: 0x1700A063 RID: 41059
		// (get) Token: 0x0601F189 RID: 127369
		string ResourceID { get; }

		// Token: 0x1700A064 RID: 41060
		// (get) Token: 0x0601F18A RID: 127370
		SyncChangeBatch SyncChanges { get; }

		// Token: 0x1700A065 RID: 41061
		// (get) Token: 0x0601F18B RID: 127371
		BitsUploadInfo UploadInfo { get; }

		// Token: 0x1700A066 RID: 41062
		// (get) Token: 0x0601F18C RID: 127372
		SyncSubscriptionCreationParameters SubscriptionCreateInfo { get; }

		// Token: 0x1700A067 RID: 41063
		// (get) Token: 0x0601F18D RID: 127373
		string ETagToMatch { get; }
	}
}
