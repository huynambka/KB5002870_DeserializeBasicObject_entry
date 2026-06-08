using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;

namespace Cobalt.DataElementSync;

public class SyncFragmentsForIndexNode : SyncFragmentsForNode
{
	private readonly List<IndexNodeSyncFragment> _syncFragments;

	public IList<IndexNodeSyncFragment> IndexNodeSyncFragments => _syncFragments;

	public override DataElementGraphNodeId NodeId
	{
		get
		{
			if (_syncFragments.Count <= 0)
			{
				return DataElementGraphNodeId.Nil;
			}
			return _syncFragments[0].NodeId;
		}
	}

	public SyncFragmentsForIndexNode()
	{
		_syncFragments = new List<IndexNodeSyncFragment>();
	}

	public SyncFragmentsForIndexNode(DataElementGraphNodeId id, DataElementGraphNodeType nodeType, IndexNodeEdges edges)
	{
		_syncFragments = new List<IndexNodeSyncFragment>
		{
			new IndexNodeTypeSyncFragment
			{
				NodeId = id,
				NodeType = nodeType
			},
			new IndexNodeEdgeSyncFragment(id, edges)
		};
	}

	public void Add(IndexNodeSyncFragment syncFragment)
	{
		if (!NodeId.IsNil && NodeId != syncFragment.NodeId)
		{
			throw new ArgumentException("SyncFragment is not for this graph node");
		}
		_syncFragments.Add(syncFragment);
	}

	public IndexNodeTypeSyncFragment GetTypeSyncFragmentIfExists()
	{
		return _syncFragments.OfType<IndexNodeTypeSyncFragment>().FirstOrDefault();
	}

	public IEnumerable<IndexNodeEdge> GetEdges()
	{
		foreach (IndexNodeEdgeSyncFragment indexNodeEdgeSyncFragment in _syncFragments.OfType<IndexNodeEdgeSyncFragment>())
		{
			foreach (IndexNodeEdge edge in indexNodeEdgeSyncFragment.Edges.Values)
			{
				DataElementGraphNodeId nodeId = indexNodeEdgeSyncFragment.NodeId;
				IndexNodeEdge indexNodeEdge = edge;
				DataElementGraphNodeId targetNodeId = indexNodeEdge.TargetNodeId;
				IndexNodeEdge indexNodeEdge2 = edge;
				BinaryId edgeId = indexNodeEdge2.EdgeId;
				IndexNodeEdge indexNodeEdge3 = edge;
				yield return new IndexNodeEdge(nodeId, targetNodeId, edgeId, indexNodeEdge3.SerialNumber);
			}
		}
	}

	public override IEnumerator<SyncFragment> GetEnumerator()
	{
		return _syncFragments.GetEnumerator();
	}

	public override bool Equals(SyncFragmentsForNode other)
	{
		if (!base.Equals(other))
		{
			return false;
		}
		throw new NotImplementedException();
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(base.GetHashCode(), Hashing.CombineHashes(_syncFragments));
	}
}
