using System;
using Cobalt.Base.Graphing;

namespace Cobalt;

public abstract class NoChildrenDataElementNode : DataElementNode
{
	public override int CountOfChildren => 0;

	protected NoChildrenDataElementNode(NewArgs newArgs = null)
		: base(newArgs)
	{
	}

	protected NoChildrenDataElementNode(DataElement dataElement, int refCount)
		: base(dataElement, refCount)
	{
	}

	protected NoChildrenDataElementNode(DataElementGraphNodeId id, SerialNumber serialNumber, int refCount)
		: base(id, serialNumber, refCount)
	{
	}

	public override DataElementGraphNode GetChild(int index, bool onlyIfLoaded = false)
	{
		throw new ArgumentOutOfRangeException("index");
	}

	internal override void ResolveDelayLoadedChildren(PersistedGraph<DataElementGraphNodeId, DataElementGraphNode, DataElementGraphNew, DataElementGraphNode, SingleRootId, DataElementGraphUpdate>.NodeGetter nodeGetter)
	{
	}
}
