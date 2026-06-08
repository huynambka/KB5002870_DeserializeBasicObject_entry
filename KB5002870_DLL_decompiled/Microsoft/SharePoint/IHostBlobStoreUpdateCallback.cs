using Cobalt.BlobStorage;

namespace Microsoft.SharePoint;

internal interface IHostBlobStoreUpdateCallback
{
	ulong GetStartBsn(TransactionContext transactionContext = TransactionContext.Normal);
}
