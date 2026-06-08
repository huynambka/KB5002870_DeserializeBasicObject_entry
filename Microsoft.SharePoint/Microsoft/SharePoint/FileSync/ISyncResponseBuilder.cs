using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003414 RID: 13332
	internal interface ISyncResponseBuilder<T>
	{
		// Token: 0x0601F204 RID: 127492
		SyncResponseContext BuildResponse(T responseData);
	}
}
