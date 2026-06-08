using System;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.DataElementSync;

namespace Cobalt;

public sealed class UnresolvedDataElementGraphNode : DataElementGraphNode
{
	public override int CountOfChildren => 0;

	public override DataElementGraphNodeType NodeType => new DataElementGraphNodeType(IdSpace.Core, 2u);

	public override ulong SerializedSize => 0uL;

	public UnresolvedDataElementGraphNode(DataElementGraphNodeId id, int refCount)
		: base(id, refCount)
	{
	}

	public override string ToString()
	{
		return $"UnresolvedDataElementGraphNode:{Id}";
	}

	public override DataElementGraphNode GetChild(int index, bool onlyIfLoaded = false)
	{
		throw new ArgumentOutOfRangeException("index");
	}

	public override DataElementGraphNodeId GetChildId(int index)
	{
		throw new ArgumentOutOfRangeException();
	}

	public override int GetContentHash()
	{
		return 0;
	}

	public override SyncFragmentsForNode ToSyncFragments()
	{
		throw new NotImplementedException();
	}

	internal override void ResolveDelayLoadedChildren(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
	}

	public override object ToDiagnosticDump()
	{
		throw new NotImplementedException();
	}

	protected override void OnDiagnosticDump(DiagnosticDumpTable table)
	{
		throw new NotImplementedException();
	}

	public override bool AreNodeContentsEqual(DataElementGraphNode other)
	{
		throw new NotImplementedException();
	}
}
