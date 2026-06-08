using System;
using Cobalt.Base;
using Cobalt.Base.Graphing;

namespace Cobalt;

public class MissingDataElementNode : DataElementNode
{
	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 2u);

	public MissingDataElementNode(DataElement dataElement, int refCount)
		: base(dataElement, refCount)
	{
	}

	public override DataElementGraphNodeId GetChildId(int index)
	{
		throw new ArgumentOutOfRangeException("index");
	}

	public override int GetContentHash()
	{
		return 0;
	}

	protected override DataElement OnGetDataElement()
	{
		throw new NotSupportedException();
	}

	public override bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		MissingDataElementNode missingDataElementNode = other as MissingDataElementNode;
		return missingDataElementNode != null;
	}

	internal override void ResolveDelayLoadedChildren(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
	}
}
