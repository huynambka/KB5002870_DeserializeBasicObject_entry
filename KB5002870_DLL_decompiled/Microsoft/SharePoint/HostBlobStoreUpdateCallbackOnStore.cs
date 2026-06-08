using Cobalt;
using Cobalt.BlobStorage;

namespace Microsoft.SharePoint;

internal class HostBlobStoreUpdateCallbackOnStore : IHostBlobStoreUpdateCallback
{
	private readonly HostBlobStore _hostBlobStore;

	public HostBlobStoreUpdateCallbackOnStore(HostBlobStore hostBlobStore)
	{
		_hostBlobStore = hostBlobStore;
	}

	public ulong GetStartBsn(TransactionContext transactionContext = TransactionContext.Normal)
	{
		return _hostBlobStore.GetCurrentStoreBsn(transactionContext);
	}
}
