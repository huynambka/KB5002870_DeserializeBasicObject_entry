using System;

namespace Cobalt;

public abstract class DataElementGraphStore
{
	public DataElementGraphStoreUpdate CurrentUpdate { get; internal set; }

	public virtual void RefreshCoherentView()
	{
	}

	public abstract DataElementGraphStoreUpdate CreateUpdateTransaction(DataElementGraphUpdateOptions options = null);

	public abstract DataElementGraphNodeId GetRoot();

	public DataElementGraphNode LoadNode(DataElementGraphNodeId id)
	{
		if (id.IsNil)
		{
			throw new ArgumentOutOfRangeException();
		}
		return OnLoadNode(id);
	}

	public abstract void RevertLoad(IndexNode node);

	public abstract bool ExistsAndConnected(DataElementGraphNodeId id);

	protected abstract DataElementGraphNode OnLoadNode(DataElementGraphNodeId id);

	public abstract Knowledge GetStoreKnowledge();

	public abstract long GetApproxStoreSize();
}
