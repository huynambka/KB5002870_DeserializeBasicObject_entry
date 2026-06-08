using System.Collections.Generic;

namespace Cobalt;

public class ReadOnlyDataElementGraphStoreFromDataElements : DataElementGraphStoreFromDataElementsBase
{
	private readonly StorageIndex _storageIndex;

	private readonly DataElementCollection _dataElements;

	private readonly Dictionary<DataElementGraphNodeId, int> _refCounts;

	public override StorageIndex StorageIndex => _storageIndex;

	public override DataElementCollection DataElements => _dataElements;

	public override IDictionary<DataElementGraphNodeId, int> RefCounts => _refCounts;

	public ReadOnlyDataElementGraphStoreFromDataElements(DataElementCollection dataElements, StorageIndex storageIndex)
	{
		_dataElements = dataElements;
		_storageIndex = storageIndex;
		_refCounts = DataElementReferenceGraph.CalculateRefCounts(dataElements, storageIndex);
	}

	public ReadOnlyDataElementGraphStoreFromDataElements(IEnumerable<DataElement> dataElements, StorageIndex storageIndex)
		: this(new DataElementCollection(dataElements), storageIndex)
	{
	}
}
