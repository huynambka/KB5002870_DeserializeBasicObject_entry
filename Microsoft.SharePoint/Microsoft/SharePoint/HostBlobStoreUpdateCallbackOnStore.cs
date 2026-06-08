using System;
using Cobalt;
using Cobalt.BlobStorage;

namespace Microsoft.SharePoint
{
	// Token: 0x02001457 RID: 5207
	internal class HostBlobStoreUpdateCallbackOnStore : IHostBlobStoreUpdateCallback
	{
		// Token: 0x0600D1BC RID: 53692 RVA: 0x0053641C File Offset: 0x0053461C
		public HostBlobStoreUpdateCallbackOnStore(HostBlobStore hostBlobStore)
		{
			this._hostBlobStore = hostBlobStore;
		}

		// Token: 0x0600D1BD RID: 53693 RVA: 0x0053642B File Offset: 0x0053462B
		public ulong GetStartBsn(TransactionContext transactionContext = TransactionContext.Normal)
		{
			return this._hostBlobStore.GetCurrentStoreBsn(transactionContext);
		}

		// Token: 0x04008585 RID: 34181
		private readonly HostBlobStore _hostBlobStore;
	}
}
