namespace Cobalt;

public interface IHostBlobStoreIdAllocator : IHostBlobStoreIdAllocatorResult
{
	ulong AllocateBsn();

	void EnsureUpToBsn(ulong bsn);

	ulong AllocateHostBlobId();

	void EnsureUpToHostBlobId(ulong hostBlobId);

	IHostBlobStoreIdAllocatorResult GetIdAllocatorUpdate();

	IHostBlobStoreIdAllocator CreateForkedAllocator();
}
