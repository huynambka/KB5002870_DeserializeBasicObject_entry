using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Graphing;

namespace Cobalt;

public class TopologyCreator
{
	public class ChildRequestor
	{
		private readonly TopologyCreator _topologyCreator;

		public ChildRequestor(TopologyCreator topologyCreator)
		{
			_topologyCreator = topologyCreator;
		}

		public void RequestChild(DataElementGraphNodeId id)
		{
			_topologyCreator._nodeRequests.Push(id);
		}
	}

	public class RequestedNodeGetter : PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter
	{
		private readonly TopologyCreator _topologyCreator;

		protected override ErrorValue ErrorIfWrongType => ErrorValue.DataElementGraphCorruptTryingToUpdateIndexToNonExistantDataElement;

		public RequestedNodeGetter(TopologyCreator topologyCreator)
		{
			_topologyCreator = topologyCreator;
		}

		public override DataElementGraphNode GetNode(DataElementGraphNodeId id)
		{
			if (!_topologyCreator._nodes.TryGetValue(id, out var value))
			{
				throw new InvalidOperationException("Node was not requested");
			}
			return value;
		}
	}

	public abstract class NodeCreator
	{
		public abstract DataElementGraphNode Node { get; }

		public bool IsFinished { get; private set; }

		public abstract void RequestChildren(ChildRequestor childRequestor);

		public void Finish(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
		{
			if (IsFinished)
			{
				throw new InvalidOperationException("Already finished");
			}
			IsFinished = true;
			OnFinish(nodeGetter);
		}

		protected abstract void OnFinish(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter);
	}

	public abstract class NodeFromDataElementCreator : NodeCreator
	{
		public DataElement DataElement { get; private set; }

		protected NodeFromDataElementCreator(DataElement dataElement)
		{
			DataElement = dataElement;
		}

		public override void RequestChildren(ChildRequestor childRequestor)
		{
			foreach (DataElementGraphNodeId reference in DataElement.References)
			{
				childRequestor.RequestChild(reference);
			}
		}
	}

	private readonly Func<DataElementGraphNodeId, NodeCreator> _getNodeCreator;

	private readonly DataElementGraphNew _graph;

	private readonly DataElementCollection _sourceCollection;

	private readonly Stack<DataElementGraphNodeId> _nodeRequests;

	private readonly Dictionary<DataElementGraphNodeId, DataElementGraphNode> _nodes;

	private readonly HashSet<DataElementGraphNodeId> _nodesCreated;

	public IEnumerable<DataElementGraphNodeId> DataElementsCreated => _nodesCreated;

	public TopologyCreator(DataElementGraphNew graph, DataElementCollection sourceCollection, Func<DataElementGraphNodeId, NodeCreator> getNodeCreator = null)
	{
		_graph = graph;
		_sourceCollection = sourceCollection;
		_getNodeCreator = getNodeCreator;
		_nodeRequests = new Stack<DataElementGraphNodeId>();
		_nodes = new Dictionary<DataElementGraphNodeId, DataElementGraphNode>();
		_nodesCreated = new HashSet<DataElementGraphNodeId>();
	}

	public DataElementNode CreateTopology(DataElementGraphUpdate update, DataElementGraphNodeId id)
	{
		using (new LogScope(ComponentId.DataElementGraphNew, Log.Level.Verbose, "Creating topology for {0}", id))
		{
			Dictionary<DataElementGraphNodeId, NodeCreator> dictionary = new Dictionary<DataElementGraphNodeId, NodeCreator>();
			ChildRequestor childRequestor = new ChildRequestor(this);
			_nodeRequests.Push(id);
			while (_nodeRequests.Any())
			{
				DataElementGraphNodeId dataElementGraphNodeId = _nodeRequests.Pop();
				DataElementGraphNode node = _graph.GetNode(dataElementGraphNodeId);
				if (node != null)
				{
					if (!_nodes.ContainsKey(node.Id))
					{
						_nodes.Add(node.Id, node);
					}
				}
				else
				{
					if (dictionary.ContainsKey(dataElementGraphNodeId))
					{
						continue;
					}
					NodeCreator nodeCreator = null;
					if (_sourceCollection.TryGetDataElement(dataElementGraphNodeId, out var dataElement))
					{
						Log.WriteTag(23660119u, ComponentId.DataElementGraphNew, Log.Level.Verbose, "Creating data element {0}", dataElementGraphNodeId);
						nodeCreator = dataElement.GetNodeCreator();
					}
					if (nodeCreator == null && _getNodeCreator != null)
					{
						nodeCreator = _getNodeCreator(dataElementGraphNodeId);
					}
					if (nodeCreator == null)
					{
						if (dataElementGraphNodeId.IsIndexNodeId)
						{
							throw new ErrorExceptionTag(23660120u, ErrorValue.ClientReferencedIndexNodeNotFound);
						}
						throw new ErrorExceptionTag(23660121u, ErrorValue.ClientReferencedDataElementNotFound);
					}
					_nodes.Add(nodeCreator.Node.Id, nodeCreator.Node);
					_nodesCreated.Add(nodeCreator.Node.Id);
					nodeCreator.RequestChildren(childRequestor);
					dictionary.Add(dataElementGraphNodeId, nodeCreator);
				}
			}
			RequestedNodeGetter requestedNodeGetter = new RequestedNodeGetter(this);
			foreach (NodeCreator value in dictionary.Values)
			{
				value.Finish(requestedNodeGetter);
			}
			return requestedNodeGetter.GetNode<DataElementNode>(id);
		}
	}
}
