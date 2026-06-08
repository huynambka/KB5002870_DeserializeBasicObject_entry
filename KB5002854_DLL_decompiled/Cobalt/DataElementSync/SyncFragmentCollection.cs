using System.Collections;
using System.Collections.Generic;

namespace Cobalt.DataElementSync;

public class SyncFragmentCollection : IEnumerable<SyncFragmentsForNode>, IEnumerable
{
	private readonly Dictionary<DataElementGraphNodeId, SyncFragmentsForNode> _nodeToSyncFragments;

	public DataElementGraphNodeId? RootIfDefined { get; private set; }

	public IEnumerable<SyncFragmentsForNode> AllSyncFragmentsByNode => _nodeToSyncFragments.Values;

	public SyncFragmentCollection(IEnumerable<SyncFragment> syncFragments)
	{
		_nodeToSyncFragments = new Dictionary<DataElementGraphNodeId, SyncFragmentsForNode>();
		foreach (SyncFragment syncFragment in syncFragments)
		{
			GraphRootSyncFragment graphRootSyncFragment = syncFragment as GraphRootSyncFragment;
			CompleteDataElementNodeSyncFragment completeDataElementNodeSyncFragment = syncFragment as CompleteDataElementNodeSyncFragment;
			if (graphRootSyncFragment != null)
			{
				RootIfDefined = graphRootSyncFragment.NodeId;
				continue;
			}
			if (completeDataElementNodeSyncFragment != null)
			{
				_nodeToSyncFragments[completeDataElementNodeSyncFragment.NodeId] = new SyncFragmentsForCompleteDataElementNode(completeDataElementNodeSyncFragment);
				continue;
			}
			IndexNodeSyncFragment indexNodeSyncFragment = (IndexNodeSyncFragment)syncFragment;
			SyncFragmentsForIndexNode syncFragmentsForIndexNode;
			if (_nodeToSyncFragments.TryGetValue(indexNodeSyncFragment.NodeId, out var value))
			{
				syncFragmentsForIndexNode = value as SyncFragmentsForIndexNode;
				if (syncFragmentsForIndexNode == null)
				{
					throw new ErrorExceptionTag(36235215u, ErrorValue.InconsistentDataElementGraphNode);
				}
			}
			else
			{
				syncFragmentsForIndexNode = new SyncFragmentsForIndexNode();
				_nodeToSyncFragments.Add(indexNodeSyncFragment.NodeId, syncFragmentsForIndexNode);
			}
			syncFragmentsForIndexNode.Add(indexNodeSyncFragment);
		}
	}

	public SyncFragmentsForNode GetSyncFragmentsForNode(DataElementGraphNodeId nodeId)
	{
		_nodeToSyncFragments.TryGetValue(nodeId, out var value);
		return value;
	}

	public IEnumerable<IndexNodeEdge> GetEdges()
	{
		return null;
	}

	public IEnumerator<SyncFragmentsForNode> GetEnumerator()
	{
		return _nodeToSyncFragments.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
