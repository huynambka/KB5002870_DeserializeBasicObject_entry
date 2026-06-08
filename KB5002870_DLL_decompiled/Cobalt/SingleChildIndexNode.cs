using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.DataElementSync;

namespace Cobalt;

public abstract class SingleChildIndexNode : IndexNode
{
	public abstract DataElementGraphNode DefaultChild { get; set; }

	public abstract DataElementGraphNodeId DefaultChildId { get; }

	public override IEnumerable<KeyValuePair<BinaryId, DataElementGraphNodeId>> EdgeAndChildIds => new KeyValuePair<BinaryId, DataElementGraphNodeId>(BinaryId.Nil, DefaultChildId).AsEnumerable();

	public override IEnumerable<IndexNodeEdge> Edges => new IndexNodeEdge[1]
	{
		new IndexNodeEdge(Id, DefaultChildId, BinaryId.Nil, base.SerialNumber)
	};

	public override IEnumerable<IndexEntryBase> IndexEntries => new IndexEntry[1]
	{
		new IndexEntry(Id, BinaryId.Nil, DefaultChildId, base.Type, base.SerialNumber)
	};

	protected SingleChildIndexNode(DataElementGraphNodeId id, int refCount = 0)
		: base(id, refCount)
	{
	}

	public override void FinishConstructFromSyncFragments(SyncFragmentsForIndexNode syncFragmentsForIndexNode, PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
		throw new NotSupportedException();
	}

	public override string ToString()
	{
		return $"IndexNode:{Id}, Child={DefaultChildId}";
	}

	public override bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		if (!(other is SingleChildIndexNode singleChildIndexNode))
		{
			return false;
		}
		return Id == singleChildIndexNode.Id;
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Id", Id);
		diagnosticDumpTable.AddRow("Data Element Child", DefaultChildId);
		diagnosticDumpTable.AddRow("SerialNumber", base.SerialNumber);
		return diagnosticDumpTable;
	}

	public override DataElementGraphNodeId GetChildId(BinaryId edgeId)
	{
		if (!edgeId.IsNil)
		{
			return DataElementGraphNodeId.Nil;
		}
		return DefaultChildId;
	}

	public override DataElementGraphNode GetChild(BinaryId edgeId)
	{
		if (!edgeId.IsNil)
		{
			return null;
		}
		return DefaultChild;
	}

	public override BinaryId GetChildId(DataElementGraphNode child)
	{
		throw new NotImplementedException();
	}

	public override void SyncEdge(BinaryId edgeId, DataElementGraphNode targetNode, SerialNumber serialNumber)
	{
		if (!edgeId.IsNil)
		{
			throw new ErrorExceptionTag(36235213u, base.TheGraph.SchemaError);
		}
		DefaultChild = targetNode;
	}
}
public abstract class SingleChildIndexNode<TDerived, TChild> : SingleChildIndexNode where TDerived : SingleChildIndexNode<TDerived, TChild> where TChild : DataElementGraphNode
{
	private readonly ByTypeDelayLoadedChildren<TChild> _child;

	protected override PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.IDelayLoadedChildren DerivedDelayLoadedChildrenX => _child;

	protected override bool IsDelayLoadedChildrenXImplemented => true;

	public sealed override DataElementGraphNode DefaultChild
	{
		get
		{
			return ChildDataElement;
		}
		set
		{
			if (value == null)
			{
				ChildDataElement = null;
				return;
			}
			if (!(value is TChild childDataElement))
			{
				throw new ErrorExceptionTag(23660128u, base.TheGraph.SchemaError);
			}
			ChildDataElement = childDataElement;
		}
	}

	public override DataElementGraphNodeId DefaultChildId
	{
		get
		{
			if (_child.Count == 0)
			{
				return DataElementGraphNodeId.Nil;
			}
			return _child.GetChildId();
		}
	}

	public TChild ChildDataElement
	{
		get
		{
			return _child.GetChild<TChild>(onlyIfLoaded: false, nullIfNotExist: true);
		}
		set
		{
			TChild childDataElement = ChildDataElement;
			_child.SetChild(value);
			OnChildChanged(childDataElement, ChildDataElement);
		}
	}

	protected SingleChildIndexNode(DataElementGraphNodeId id)
		: base(id)
	{
		_child = new ByTypeDelayLoadedChildren<TChild>(this);
	}

	protected SingleChildIndexNode(DataElementGraphNodeId id, IndexNodeEdges edges, int refCount)
		: base(id, refCount)
	{
		IndexNodeEdge indexNodeEdge = edges.Values.Single(ErrorValue.DataElementGraphIndexNodeWithUnexpectedChildren);
		_child = new ByTypeDelayLoadedChildren<TChild>(this, indexNodeEdge.TargetNodeId);
		base.SerialNumber = indexNodeEdge.SerialNumber;
	}

	public override DataElementGraphNodeId GetChildId(int index)
	{
		if (index != 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		return DefaultChildId;
	}

	public override void SetChild(BinaryId edgeId, DataElementGraphNode child)
	{
		if (!edgeId.IsNil)
		{
			throw new ErrorExceptionTag(23660127u, base.TheGraph.SchemaError);
		}
		DefaultChild = child;
	}

	public override void Revert(ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
	{
		_child.UpdateChildren(edges.Values);
	}

	public TDerived WithChild(TChild child)
	{
		if (ChildDataElement != null)
		{
			throw new InvalidOperationException("Node already has a child");
		}
		ChildDataElement = child;
		return (TDerived)this;
	}

	protected virtual void OnChildChanged(TChild before, TChild after)
	{
	}
}
