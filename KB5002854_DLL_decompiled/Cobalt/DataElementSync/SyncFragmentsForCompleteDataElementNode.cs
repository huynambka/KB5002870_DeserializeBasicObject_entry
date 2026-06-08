using System.Collections.Generic;

namespace Cobalt.DataElementSync;

public class SyncFragmentsForCompleteDataElementNode : SyncFragmentsForNode
{
	public CompleteDataElementNodeSyncFragment SyncFragment { get; private set; }

	public override DataElementGraphNodeId NodeId => SyncFragment.NodeId;

	public SyncFragmentsForCompleteDataElementNode(CompleteDataElementNodeSyncFragment syncFragment)
	{
		SyncFragment = syncFragment;
	}

	public override IEnumerator<SyncFragment> GetEnumerator()
	{
		yield return SyncFragment;
	}

	public override bool Equals(SyncFragmentsForNode other)
	{
		if (!base.Equals(other))
		{
			return false;
		}
		if (other is SyncFragmentsForCompleteDataElementNode syncFragmentsForCompleteDataElementNode)
		{
			return syncFragmentsForCompleteDataElementNode.SyncFragment.Equals(SyncFragment);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(base.GetHashCode(), SyncFragment.GetHashCode());
	}
}
