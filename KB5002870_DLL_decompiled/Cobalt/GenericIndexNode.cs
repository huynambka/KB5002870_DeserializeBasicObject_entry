using System;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.DataElementStorage.GenericStore;
using Cobalt.StreamStorage;

namespace Cobalt;

public class GenericIndexNode : MultiChildIndexNode
{
	public DataElementGraphNode DefaultChild
	{
		get
		{
			return GetChild(BinaryId.Nil);
		}
		set
		{
			SetChild(BinaryId.Nil, value);
		}
	}

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 3u);

	public override string FriendlyName => "Generic";

	public override string DiagnosticNodeString => "";

	public GenericIndexNode(DataElementGraphUpdate update, DataElementGraphNodeId id)
		: base(update, id)
	{
	}

	public GenericIndexNode(DataElementGraphUpdate update)
		: base(update)
	{
	}

	public GenericIndexNode(DataElementGraphNodeId id, IndexNodeMetadata nodeMetadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
		: base(id, nodeMetadata, edges)
	{
	}

	public GenericIndexNode(DataElementGraphNodeId id, NewIndexNodeMetadata nodeMetadata, ISortedDictionary<BinaryId, DataElementGraphNodeId> edges)
		: base(id, nodeMetadata, edges)
	{
	}

	public GenericIndexNode(DataElementGraphNodeId id, IndexNodeEdges edges, int refCount)
		: base(id, edges, refCount)
	{
	}

	public MultiChildIndexNode WithChild(DataElementGraphNode child)
	{
		if (DefaultChild != null)
		{
			throw new InvalidOperationException("Node already has a child");
		}
		DefaultChild = child;
		return this;
	}
}
