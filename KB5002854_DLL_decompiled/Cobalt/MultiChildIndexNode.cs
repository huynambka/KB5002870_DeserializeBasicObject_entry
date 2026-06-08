using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.DataElementStorage.GenericStore;
using Cobalt.DataElementSync;
using Cobalt.StreamStorage;

namespace Cobalt;

public abstract class MultiChildIndexNode : IndexNode
{
	private class OurDelayLoadedDictionaryList : DelayLoadedDictionaryList<BinaryId, DataElementGraphNode, DataElementGraphNodeId>
	{
		private readonly MultiChildIndexNode _node;

		private int _id;

		public OurDelayLoadedDictionaryList(MultiChildIndexNode node, DataElementGraphStoreUpdate update)
			: base(update.GetWriteableIndexForNode(node.Id, node.StoredEdgesInSharedIndex))
		{
			_node = node;
			_id = update.UniqueInstanceId;
		}

		public OurDelayLoadedDictionaryList(MultiChildIndexNode node, ISortedDictionary<BinaryId, DataElementGraphNodeId> keyToId)
			: base(keyToId)
		{
			_node = node;
		}

		protected override void OnBeforeUpdate()
		{
			base.OnBeforeUpdate();
			if (_node.TheGraph != null && _id != _node.TheGraph.Store.CurrentUpdate.UniqueInstanceId)
			{
				Substitute(_node.TheGraph.Store.CurrentUpdate.GetWriteableIndexForNode(_node.Id, _node.StoredEdgesInSharedIndex));
				_id = _node.TheGraph.Store.CurrentUpdate.UniqueInstanceId;
			}
		}
	}

	private DelayLoadedChildDictionary<BinaryId, DataElementGraphNode> _children;

	public DelayLoadedChildDictionary<BinaryId, DataElementGraphNode> ChildDictionary => _children;

	protected sealed override PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.IDelayLoadedChildren DerivedDelayLoadedChildrenX => _children;

	protected override bool IsDelayLoadedChildrenXImplemented => true;

	public override IEnumerable<KeyValuePair<BinaryId, DataElementGraphNodeId>> EdgeAndChildIds => _children.KeyIdPairs;

	public override IEnumerable<IndexNodeEdge> Edges => _children.KeyIdPairs.Select((KeyValuePair<BinaryId, DataElementGraphNodeId> x) => new IndexNodeEdge(Id, x.Value, x.Key, base.SerialNumber));

	public sealed override IEnumerable<IndexEntryBase> IndexEntries
	{
		get
		{
			List<IndexEntry> list = _children.KeyIdPairs.Select((KeyValuePair<BinaryId, DataElementGraphNodeId> x) => new IndexEntry(Id, x.Key, x.Value, base.Type)).ToList();
			if (list.Count > 0)
			{
				return list;
			}
			return new IndexTypeEntry[1]
			{
				new IndexTypeEntry(Id, base.Type, SerialNumber.New())
			};
		}
	}

	protected MultiChildIndexNode(DataElementGraphUpdate update, DataElementGraphNodeId id)
		: base(id)
	{
		_children = new DelayLoadedChildDictionary<BinaryId, DataElementGraphNode>(this, new OurDelayLoadedDictionaryList(this, update.StoreUpdate));
	}

	protected MultiChildIndexNode(DataElementGraphUpdate update)
		: this(update, DataElementGraphNodeId.New())
	{
	}

	protected MultiChildIndexNode(DataElementGraphNodeId id, IndexNodeMetadata nodeMetadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
		: base(id, checked((int)nodeMetadata.RefCount))
	{
		_children = new DelayLoadedChildDictionary<BinaryId, DataElementGraphNode>(this, new OurDelayLoadedDictionaryList(this, edges));
	}

	protected MultiChildIndexNode(DataElementGraphNodeId id, NewIndexNodeMetadata nodeMetadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
		: base(id, checked((int)nodeMetadata.RefCount))
	{
		_children = new DelayLoadedChildDictionary<BinaryId, DataElementGraphNode>(this, new OurDelayLoadedDictionaryList(this, edges));
	}

	protected MultiChildIndexNode(DataElementGraphNodeId id, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges, int refCount)
		: base(id, refCount)
	{
		_children = new DelayLoadedChildDictionary<BinaryId, DataElementGraphNode>(this, new OurDelayLoadedDictionaryList(this, edges));
	}

	public override void FinishConstructFromSyncFragments(SyncFragmentsForIndexNode syncFragmentsForIndexNode, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		MarkDirty(DirtyReason.ChildAdded);
		_children = new DelayLoadedChildDictionary<BinaryId, DataElementGraphNode>(this, new DelayLoadedDictionaryList<BinaryId, DataElementGraphNode, DataElementGraphNodeId>(new SortedDictionaryInList<BinaryId, DataElementGraphNodeId>(Enumerable.Empty<KeyValuePair<BinaryId, DataElementGraphNodeId>>())));
		foreach (IndexNodeEdge edge in syncFragmentsForIndexNode.GetEdges())
		{
			_children.Add(edge.EdgeId, nodeGetter.GetNode(edge.TargetNodeId));
		}
	}

	protected MultiChildIndexNode(DataElementGraphNodeId id, IndexNodeEdges edges, int refCount = 0)
		: base(id, refCount)
	{
		_children = new DelayLoadedChildDictionary<BinaryId, DataElementGraphNode>(this, new DelayLoadedDictionaryList<BinaryId, DataElementGraphNode, DataElementGraphNodeId>(new SortedDictionaryInList<BinaryId, DataElementGraphNodeId>(edges.Select((KeyValuePair<BinaryId, IndexNodeEdge> x) => new KeyValuePair<BinaryId, DataElementGraphNodeId>(x.Key, x.Value.TargetNodeId)))));
	}

	internal sealed override void ResolveDelayLoadedChildren(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		_children.ResolveDelayLoadedChildren(nodeGetter);
	}

	public sealed override bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		throw new NotImplementedException();
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Id", Id);
		diagnosticDumpTable.AddRow("Count of Children", _children.CountOfChildren);
		diagnosticDumpTable.AddRow("SerialNumber", base.SerialNumber);
		return diagnosticDumpTable;
	}

	public sealed override DataElementGraphNodeId GetChildId(BinaryId edgeId)
	{
		throw new NotImplementedException();
	}

	public sealed override DataElementGraphNode GetChild(BinaryId edgeId)
	{
		return _children.GetChild(edgeId, onlyIfLoaded: false, nullIfNotExist: true);
	}

	public sealed override void SetChild(BinaryId edgeId, DataElementGraphNode child)
	{
		_children[edgeId] = child;
	}

	public override BinaryId GetChildId(DataElementGraphNode child)
	{
		return _children.GetChildKey(child);
	}

	public override void SyncEdge(BinaryId edgeId, DataElementGraphNode targetNode, SerialNumber serialNumber)
	{
		_children[edgeId] = targetNode;
	}

	public sealed override void Revert(ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
	{
		_children.UpdateChildren(new DelayLoadedDictionaryList<BinaryId, DataElementGraphNode, DataElementGraphNodeId>(edges));
	}
}
