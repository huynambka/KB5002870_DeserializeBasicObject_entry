using Cobalt.BlobStorage;
using Cobalt.StreamStorage;

namespace Cobalt;

public class StreamStorageOperationResult : InstrumentationScope.OperationResult
{
	public StreamStorageOperationKind OperationKind { get; set; }

	public BxStoreUser.StoreSchema StoreSchema { get; set; }

	public BxStoreVersionInfo StoreVersionInfo { get; set; }

	public Path StreamPath { get; set; }

	public ulong StreamLengthBefore { get; set; }

	public ulong StreamLengthAfter { get; set; }

	public ulong BytesReadWritten { get; set; }

	public int CountOfStreams { get; set; }

	public StreamStorageOperationResult(StreamStorageOperationKind operationKind)
	{
		OperationKind = operationKind;
	}
}
