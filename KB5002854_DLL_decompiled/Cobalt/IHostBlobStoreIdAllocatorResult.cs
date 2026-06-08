using Cobalt.BlobStorage;

namespace Cobalt;

public interface IHostBlobStoreIdAllocatorResult
{
	TransactionContext TransactionContext { get; }

	ulong StartingStoreBsn { get; }

	ulong FinishingStoreBsn { get; }

	HostBlobStoreIds CoherencyIdState { get; }

	HostBlobStoreIds UpdatedIdState { get; }
}
