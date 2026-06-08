using System;
using Cobalt.Base;
using Cobalt.Base.Graphing;

namespace Cobalt.CellStorage;

public class UnknownCellDataElementNode : DataElementNode
{
	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 1u);

	public UnknownCellDataElementNode(DataElement dataElement, int refCount)
		: base(dataElement, refCount)
	{
	}

	public override DataElementGraphNodeId GetChildId(int index)
	{
		throw new ArgumentOutOfRangeException();
	}

	public override int GetContentHash()
	{
		throw new NotImplementedException();
	}

	protected override DataElement OnGetDataElement()
	{
		throw new NotImplementedException();
	}

	public override bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		UnknownCellDataElementNode unknownCellDataElementNode = other as UnknownCellDataElementNode;
		return unknownCellDataElementNode != null;
	}

	internal override void ResolveDelayLoadedChildren(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
	}
}
