using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Graphing;

namespace Cobalt;

public class ObjectGraphIterator : GraphIterator<ObjectNode>
{
	public ObjectGraphIterator(CellNode root, bool onlyDirtyTopology = false)
		: base((Func<ObjectNode, IEnumerable<ObjectNode>>)((ObjectNode node) => GetObjectChildren(node, onlyDirtyTopology)), (Action<ObjectNode, ObjectNode>)null, root.RootObjects.Select((Tuple<RootId, ObjectNode> tuple) => tuple.Item2), iterateAllPaths: false, includeFirstCycleNode: false)
	{
	}

	public ObjectGraphIterator(ObjectNode root, bool onlyDirtyTopology = false)
		: base((Func<ObjectNode, IEnumerable<ObjectNode>>)((ObjectNode node) => GetObjectChildren(node, onlyDirtyTopology)), (Action<ObjectNode, ObjectNode>)null, root, iterateAllPaths: false, includeFirstCycleNode: false)
	{
	}

	private static IEnumerable<ObjectNode> GetObjectChildren(ObjectNode objectNode, bool onlyDirtyTopology)
	{
		if (onlyDirtyTopology)
		{
			return objectNode.ChildObjects.Where((ObjectNode node) => node.IsTopologyDirty);
		}
		return objectNode.ChildObjects;
	}
}
