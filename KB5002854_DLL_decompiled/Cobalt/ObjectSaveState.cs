using Cobalt.Base.IO;

namespace Cobalt;

public abstract class ObjectSaveState
{
	public abstract void SetDataForPartition(PartitionId partitionId, Atom data, bool inlined = true);
}
