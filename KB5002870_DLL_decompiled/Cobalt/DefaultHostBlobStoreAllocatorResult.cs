using Cobalt.BlobStorage;

namespace Cobalt;

public class DefaultHostBlobStoreAllocatorResult : IHostBlobStoreIdAllocatorResult
{
	public TransactionContext TransactionContext { get; private set; }

	public ulong StartingStoreBsn => CoherencyIdState.GetCurrentStoreBsn(TransactionContext);

	public ulong FinishingStoreBsn => UpdatedIdState.GetCurrentStoreBsn(TransactionContext);

	public HostBlobStoreIds CoherencyIdState { get; private set; }

	public HostBlobStoreIds UpdatedIdState { get; private set; }

	public DefaultHostBlobStoreAllocatorResult(TransactionContext transactionContext, HostBlobStoreIds coherencyIdState, HostBlobStoreIds updateIdState)
	{
		TransactionContext = transactionContext;
		CoherencyIdState = coherencyIdState;
		UpdatedIdState = updateIdState;
	}

	public override string ToString()
	{
		return $"Starting: {CoherencyIdState}, Updated={UpdatedIdState}";
	}
}
