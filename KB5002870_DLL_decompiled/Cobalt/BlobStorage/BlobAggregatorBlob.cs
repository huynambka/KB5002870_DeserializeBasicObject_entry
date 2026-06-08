using Cobalt.Base.IO;

namespace Cobalt.BlobStorage;

public class BlobAggregatorBlob : BlobStore.Blob
{
	public ulong WriteCorrelationId { get; set; }

	public bool FromMultiSessionUpdate { get; set; }

	public ulong EstimatedSize => checked((ulong)base.Data.Length + 40);

	public BlobAggregatorBlob(BlobStore.BlobId blobId, ulong bsn, ulong storageToken, Atom data, BlobStore.BlobProperties properties, ulong writeCorrelationId = 0uL, bool fromMultiSessionUpdate = false)
		: base(blobId, bsn, storageToken, data, properties)
	{
		WriteCorrelationId = writeCorrelationId;
		FromMultiSessionUpdate = fromMultiSessionUpdate;
	}
}
