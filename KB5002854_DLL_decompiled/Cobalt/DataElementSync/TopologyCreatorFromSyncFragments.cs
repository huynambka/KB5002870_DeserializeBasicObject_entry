using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Graphing;

namespace Cobalt.DataElementSync;

public static class TopologyCreatorFromSyncFragments
{
	public class RequestedNodeGetter : PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter
	{
		private readonly DataElementGraphNew _graph;

		private readonly IDictionary<DataElementGraphNodeId, ValueTuple<DataElementGraphNode, SyncFragmentsForNode>> _nodes;

		protected override ErrorValue ErrorIfWrongType => ErrorValue.DataElementGraphCorruptTryingToUpdateIndexToNonExistantDataElement;

		public RequestedNodeGetter(DataElementGraphNew graph, IDictionary<DataElementGraphNodeId, ValueTuple<DataElementGraphNode, SyncFragmentsForNode>> nodes)
		{
			_graph = graph;
			_nodes = nodes;
		}

		public override DataElementGraphNode GetNode(DataElementGraphNodeId id)
		{
			if (_nodes.TryGetValue(id, out var value))
			{
				return value.Item1;
			}
			DataElementGraphNode node = _graph.GetNode(id);
			if (node == null)
			{
				throw new InvalidOperationException("Node was not requested");
			}
			return node;
		}
	}

	public static void Sync(DataElementGraphNew graph, DataElementGraphUpdate update, SyncFragmentCollection syncFragments)
	{
		HashSet<DataElementGraphNodeId> hashSet = new HashSet<DataElementGraphNodeId>();
		if (syncFragments.RootIfDefined.HasValue)
		{
			graph.Root = CreateTopology(graph, update, syncFragments, syncFragments.RootIfDefined.Value, hashSet);
		}
		bool flag;
		do
		{
			flag = false;
			foreach (SyncFragmentsForIndexNode item in syncFragments.AllSyncFragmentsByNode.OfType<SyncFragmentsForIndexNode>())
			{
				if (hashSet.Contains(item.NodeId))
				{
					continue;
				}
				IndexNode node = graph.GetNode<IndexNode>(item.NodeId);
				if (node == null)
				{
					continue;
				}
				foreach (IndexNodeEdge edge in item.GetEdges())
				{
					DataElementGraphNode targetNode = CreateTopology(graph, update, syncFragments, edge.TargetNodeId, hashSet);
					node.SyncEdge(edge.EdgeId, targetNode, edge.SerialNumber);
				}
				hashSet.Add(item.NodeId);
				flag = true;
			}
		}
		while (flag);
	}

	public static DataElementGraphNode CreateTopology(DataElementGraphNew graph, DataElementGraphUpdate update, SyncFragmentCollection syncFragments, DataElementGraphNodeId nodeId, ISet<DataElementGraphNodeId> createdIndexNodes)
	{
		using (new LogScope(ComponentId.DataElementGraphNew, Log.Level.Verbose, "Creating topology for {0}", nodeId))
		{
			Dictionary<DataElementGraphNodeId, ValueTuple<DataElementGraphNode, SyncFragmentsForNode>> dictionary = new Dictionary<DataElementGraphNodeId, ValueTuple<DataElementGraphNode, SyncFragmentsForNode>>();
			Stack<DataElementGraphNodeId> stack = new Stack<DataElementGraphNodeId>();
			stack.Push(nodeId);
			while (stack.Any())
			{
				DataElementGraphNodeId dataElementGraphNodeId = stack.Pop();
				DataElementGraphNode node = graph.GetNode(dataElementGraphNodeId);
				if (node != null || dictionary.ContainsKey(dataElementGraphNodeId))
				{
					continue;
				}
				SyncFragmentsForNode syncFragmentsForNode = syncFragments.GetSyncFragmentsForNode(dataElementGraphNodeId);
				if (syncFragmentsForNode == null)
				{
					throw new ErrorExceptionTag(36235216u, ErrorValue.ClientReferencedDataElementNotFound);
				}
				SyncFragmentsForCompleteDataElementNode syncFragmentsForCompleteDataElementNode = syncFragmentsForNode as SyncFragmentsForCompleteDataElementNode;
				SyncFragmentsForIndexNode syncFragmentsForIndexNode = syncFragmentsForNode as SyncFragmentsForIndexNode;
				if (syncFragmentsForCompleteDataElementNode != null)
				{
					DataElementNode dataElementNode = DataElementNode.LoadCreate(dataElementGraphNodeId, syncFragmentsForCompleteDataElementNode.SyncFragment);
					dictionary.Add(dataElementNode.Id, new ValueTuple<DataElementGraphNode, SyncFragmentsForNode>(dataElementNode, syncFragmentsForNode));
					foreach (DataElementGraphNodeId item3 in (IEnumerable<DataElementGraphNodeId>)syncFragmentsForCompleteDataElementNode.SyncFragment.Children)
					{
						stack.Push(item3);
					}
					continue;
				}
				if (syncFragmentsForIndexNode != null)
				{
					IndexNodeTypeSyncFragment typeSyncFragmentIfExists = syncFragmentsForIndexNode.GetTypeSyncFragmentIfExists();
					if (typeSyncFragmentIfExists == null)
					{
						throw new ErrorExceptionTag(36235217u, ErrorValue.ClientReferencedIndexNodeNotFound);
					}
					IndexNode indexNode = IndexNode.Create(update, dataElementGraphNodeId, typeSyncFragmentIfExists);
					dictionary.Add(indexNode.Id, new ValueTuple<DataElementGraphNode, SyncFragmentsForNode>(indexNode, syncFragmentsForNode));
					createdIndexNodes.Add(dataElementGraphNodeId);
					foreach (IndexNodeEdge edge in syncFragmentsForIndexNode.GetEdges())
					{
						stack.Push(edge.TargetNodeId);
					}
					continue;
				}
				throw new MissingCodeException();
			}
			RequestedNodeGetter requestedNodeGetter = new RequestedNodeGetter(graph, dictionary);
			foreach (KeyValuePair<DataElementGraphNodeId, ValueTuple<DataElementGraphNode, SyncFragmentsForNode>> item4 in dictionary)
			{
				_ = item4.Key;
				DataElementGraphNode item = item4.Value.Item1;
				SyncFragmentsForNode item2 = item4.Value.Item2;
				if (item is DataElementNode dataElementNode2)
				{
					dataElementNode2.FinishConstructFromSyncFragments(((SyncFragmentsForCompleteDataElementNode)item2).SyncFragment, requestedNodeGetter);
					continue;
				}
				IndexNode indexNode2 = (IndexNode)item;
				indexNode2.FinishConstructFromSyncFragments((SyncFragmentsForIndexNode)item2, requestedNodeGetter);
			}
			return requestedNodeGetter.GetNode(nodeId);
		}
	}
}
