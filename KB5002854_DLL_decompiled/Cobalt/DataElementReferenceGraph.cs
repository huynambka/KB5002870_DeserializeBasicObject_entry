using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Graphing;

namespace Cobalt;

public class DataElementReferenceGraph : Graph<DataElementReferenceGraph.Node, DataElementReferenceGraph>
{
	public class Node : GraphNode<Node, DataElementReferenceGraph>
	{
		private readonly List<Node> _children = new List<Node>();

		public override IList<Node> ChildList => _children;

		public DataElementGraphNodeId Id { get; private set; }

		public Node(DataElementGraphNodeId id)
		{
			Id = id;
		}

		public void AddChild(Node node)
		{
			OnDerivedBeforeAddChild(node);
			_children.Add(node);
			OnDerivedAfterAddChild(node);
		}
	}

	private readonly IList<Node> _roots;

	private readonly Dictionary<DataElementGraphNodeId, Node> _nodes;

	public override IEnumerable<Node> Roots => _roots;

	public static Dictionary<DataElementGraphNodeId, int> CalculateRefCounts(DataElementCollection dataElementCollection, StorageIndex storageIndex)
	{
		Dictionary<DataElementGraphNodeId, int> dictionary = new Dictionary<DataElementGraphNodeId, int>();
		DataElementReferenceGraph dataElementReferenceGraph = new DataElementReferenceGraph(dataElementCollection, storageIndex);
		HashSet<BinaryId> hashSet = new HashSet<BinaryId>();
		DepthFirstTraverser<Node> depthFirstTraverser = new DepthFirstTraverser<Node>(dataElementReferenceGraph.GetIterator(iterateAllPaths: true, includeFirstCycleNode: true));
		checked
		{
			foreach (Node item2 in depthFirstTraverser)
			{
				byte[] first = ((depthFirstTraverser.Iterator.ParentNode != null) ? depthFirstTraverser.Iterator.ParentNode.Id.Value.ToByteArray() : new byte[0]);
				byte[] second = item2.Id.Value.ToByteArray();
				BinaryId item = new BinaryId(first.Concat(second));
				if (!hashSet.Contains(item))
				{
					if (dictionary.ContainsKey(item2.Id))
					{
						dictionary[item2.Id]++;
					}
					else
					{
						dictionary[item2.Id] = 1;
					}
				}
				hashSet.Add(item);
			}
			return dictionary;
		}
	}

	public DataElementReferenceGraph(DataElementCollection dataElementCollection, StorageIndex storageIndex)
	{
		_nodes = new Dictionary<DataElementGraphNodeId, Node>();
		foreach (DataElement item in dataElementCollection)
		{
			Node node = GetNode(item.DataElementGraphNodeId);
			foreach (DataElementGraphNodeId reference in item.References)
			{
				if (!reference.IsNil)
				{
					node.AddChild(GetNode(reference));
				}
			}
		}
		foreach (IndexEntry indexEntry in storageIndex.IndexEntries)
		{
			Node node2 = GetNode(indexEntry.NodeId);
			if (!indexEntry.Edge.TargetNodeId.IsNil)
			{
				node2.AddChild(GetNode(indexEntry.Edge.TargetNodeId));
			}
		}
		bool cyclesDetected;
		IList<Node> source = Graph<Node, DataElementReferenceGraph>.FindRoots(_nodes.Values, detectCycles: true, findCircularCycles: false, out cyclesDetected);
		Node node3 = source.FirstOrDefault((Node x) => x.Id == new DataElementGraphNodeId(IndexNodeId.Root));
		if (node3 != null)
		{
			_roots = new Node[1] { node3 };
		}
		else
		{
			_roots = new Node[0];
		}
	}

	private Node GetNode(DataElementGraphNodeId id)
	{
		if (!_nodes.TryGetValue(id, out var value))
		{
			value = new Node(id);
			_nodes.Add(value.Id, value);
		}
		return value;
	}
}
