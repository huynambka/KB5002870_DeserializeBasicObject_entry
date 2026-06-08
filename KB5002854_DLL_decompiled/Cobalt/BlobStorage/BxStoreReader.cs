using Cobalt.Base;

namespace Cobalt.BlobStorage;

public abstract class BxStoreReader : StoreReader
{
	public abstract IReadOnlyBxIndex GetIndex(BinaryId indexId);
}
