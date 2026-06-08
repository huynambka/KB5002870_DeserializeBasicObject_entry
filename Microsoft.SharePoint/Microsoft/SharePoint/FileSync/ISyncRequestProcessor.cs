using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033F0 RID: 13296
	internal interface ISyncRequestProcessor
	{
		// Token: 0x1700A03C RID: 41020
		// (get) Token: 0x0601F113 RID: 127251
		RequestType RequestType { get; }

		// Token: 0x0601F114 RID: 127252
		SyncResponseContext ProcessRequest(SyncRequestContext request);

		// Token: 0x1700A03D RID: 41021
		// (get) Token: 0x0601F115 RID: 127253
		bool IsRequestThrottled { get; }
	}
}
