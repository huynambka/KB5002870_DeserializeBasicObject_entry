using Cobalt.BlobStorage;

namespace Cobalt;

public abstract class HostBlobStoreReader : StoreReader
{
	public abstract HostBlobStoreIds HostBlobStoreIds { get; }
}
