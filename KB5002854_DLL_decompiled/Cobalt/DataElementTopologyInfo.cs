using System.Collections.Generic;
using System.Linq;

namespace Cobalt;

public class DataElementTopologyInfo
{
	public DataElementDepthFirstTraverser.TraverseInfo TraverseInfo { get; private set; }

	public ISet<DataElementGraphNodeId> RootedKeys { get; private set; }

	public ISet<DataElementGraphNodeId> OrphanedKeys { get; private set; }

	public ISet<DataElement> RootedDataElements { get; private set; }

	public ISet<DataElement> OrphanedDataElements { get; private set; }

	public DataElementTopologyInfo(DataElementCollection dataElements, DataElementId storageIndexId, DataElementGraphNodeId? root = null)
		: this(dataElements, dataElements.GetDataElement<StorageIndex>(storageIndexId), root)
	{
	}

	public DataElementTopologyInfo(DataElementCollection dataElements, StorageIndex storageIndex, DataElementGraphNodeId? root = null)
	{
		storageIndex = storageIndex ?? StorageIndex.Empty;
		HashSet<DataElementGraphNodeId> rootedKeysInternal = new HashSet<DataElementGraphNodeId>();
		HashSet<DataElement> rootedDataElementsInternal = new HashSet<DataElement>();
		TraverseInfo = new DataElementDepthFirstTraverser.TraverseInfo();
		foreach (DataElementDepthFirstTraverser.Position item in DataElementDepthFirstTraverser.Traverse(dataElements, storageIndex, root, TraverseInfo))
		{
			if (item is DataElementDepthFirstTraverser.PositionAsDataElement positionAsDataElement)
			{
				rootedDataElementsInternal.Add(positionAsDataElement.DataElement);
			}
			rootedKeysInternal.Add(item.Id);
		}
		OrphanedKeys = new HashSet<DataElementGraphNodeId>(from x in storageIndex.IndexEntries
			select x.Edge.TargetNodeId into x
			where !rootedKeysInternal.Contains(x)
			select x);
		OrphanedDataElements = new HashSet<DataElement>(dataElements.Where((DataElement x) => !x.IsEphemeral && !rootedDataElementsInternal.Contains(x)));
		RootedKeys = rootedKeysInternal;
		RootedDataElements = rootedDataElementsInternal;
	}
}
