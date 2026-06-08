using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public abstract class FdaHandler
{
	public abstract ArrayGuid? LastObservedSchemaId { get; }

	public abstract bool DataHashingEnabled { get; }

	public abstract bool GetStream(ExtendedGuid streamId, out Bytes bytes);

	public abstract void SetStream(ExtendedGuid streamId, Atom source, out Metrics metrics);

	public abstract void SetStream(ExtendedGuid streamId, Bytes source, out Metrics metrics);

	public abstract void CommitChanges(ExtendedCoherencyMode extendedCoherencyMode);

	public abstract byte[] GetDataHashForCommittedGraph(out bool success, DataHashComputeOption dataHashCompute);
}
