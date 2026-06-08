using System;
using System.Collections;
using System.Collections.Generic;

namespace Cobalt.DataElementSync;

public abstract class SyncFragmentsForNode : IEnumerable<SyncFragment>, IEnumerable, IEquatable<SyncFragmentsForNode>
{
	public abstract DataElementGraphNodeId NodeId { get; }

	public abstract IEnumerator<SyncFragment> GetEnumerator();

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public virtual bool Equals(SyncFragmentsForNode other)
	{
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (other != null)
		{
			return other.NodeId == NodeId;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != GetType())
		{
			return false;
		}
		return Equals((SyncFragmentsForNode)obj);
	}

	public override int GetHashCode()
	{
		return NodeId.GetHashCode();
	}

	public static SyncFragmentsForNode Zamboni(SyncFragmentsForNode syncFragments)
	{
		if (syncFragments is SyncFragmentsForCompleteDataElementNode result)
		{
			return result;
		}
		if (syncFragments is SyncFragmentsForIndexNode)
		{
			IndexNodeTypeSyncFragment indexNodeTypeSyncFragment = null;
			IndexNodeEdges.Builder builder = new IndexNodeEdges.Builder(syncFragments.NodeId);
			foreach (SyncFragment syncFragment in syncFragments)
			{
				IndexNodeTypeSyncFragment indexNodeTypeSyncFragment2 = syncFragment as IndexNodeTypeSyncFragment;
				if (indexNodeTypeSyncFragment2 != null)
				{
					if (indexNodeTypeSyncFragment != null && indexNodeTypeSyncFragment.NodeType != indexNodeTypeSyncFragment2.NodeType)
					{
						throw new ErrorExceptionTag(36315218u, ErrorValue.InconsistentSyncFragments);
					}
					indexNodeTypeSyncFragment = indexNodeTypeSyncFragment2;
				}
				IndexNodeEdgeSyncFragment indexNodeEdgeSyncFragment = syncFragment as IndexNodeEdgeSyncFragment;
				if (indexNodeEdgeSyncFragment != null)
				{
					builder.AddRange(indexNodeEdgeSyncFragment.Edges.Values);
				}
				if (indexNodeTypeSyncFragment2 == null && indexNodeEdgeSyncFragment == null)
				{
					throw new MissingCodeException();
				}
			}
			SyncFragmentsForIndexNode syncFragmentsForIndexNode2 = new SyncFragmentsForIndexNode();
			syncFragmentsForIndexNode2.Add(indexNodeTypeSyncFragment);
			syncFragmentsForIndexNode2.Add(new IndexNodeEdgeSyncFragment(syncFragments.NodeId, builder.FinishBuilder()));
		}
		throw new MissingCodeException();
	}
}
