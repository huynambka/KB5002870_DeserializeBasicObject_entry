using System;
using Cobalt.BlobStorage;

namespace Microsoft.SharePoint
{
	// Token: 0x02001456 RID: 5206
	internal interface IHostBlobStoreUpdateCallback
	{
		// Token: 0x0600D1BB RID: 53691
		ulong GetStartBsn(TransactionContext transactionContext = TransactionContext.Normal);
	}
}
