namespace Cobalt;

public abstract class StreamFdaRootCell : CellNode
{
	private readonly ulong _objectBatchSize;

	protected StreamFdaRootCell(CellId cellId, ulong objectBatchSize)
		: base(cellId)
	{
		_objectBatchSize = objectBatchSize;
	}

	public abstract IStreamObjectRoot GetRootCreateIfNotExist(RootId rootId);

	public void CalculateFetchObjectBatches()
	{
	}
}
