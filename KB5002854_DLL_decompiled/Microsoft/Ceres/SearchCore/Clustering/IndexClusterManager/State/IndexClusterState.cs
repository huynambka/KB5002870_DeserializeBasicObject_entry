using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.SearchCore.Admin.Clustering;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.State;

internal sealed class IndexClusterState : IReadOnlyDictionary<string, ClusterMemberState>, IReadOnlyCollection<KeyValuePair<string, ClusterMemberState>>, IEnumerable<KeyValuePair<string, ClusterMemberState>>, IEnumerable
{
	private ClusterReplicationStatus replicationState;

	private readonly IDictionary<string, ClusterMemberState> memberStates = new Dictionary<string, ClusterMemberState>();

	internal int HeardOfMemberCount => EnumerableHelper.MaxOrDefault<int>(memberStates.Values.Select((ClusterMemberState v) => v.State.MemberCount), 0);

	internal bool HasStateFromAllMembers
	{
		get
		{
			int num = EnumerableHelper.MaxOrDefault<int>(memberStates.Values.Select((ClusterMemberState v) => v.State.MemberCount), 0);
			if (memberStates.Count != num)
			{
				return false;
			}
			return memberStates.Count == HeardOfMemberCount;
		}
	}

	internal ClusterReplicationStatus ReplicationState
	{
		get
		{
			if (replicationState == null)
			{
				throw new InvalidOperationException("Replication state attempted fetched prior to cluster state object being fully built. This should not happen.");
			}
			return replicationState;
		}
		set
		{
			VerifyCompleteAndInSyncWithFetchedStates(Verify.NotNull<ClusterReplicationStatus>(value));
			SetPossiblyIncompleteReplicationState(value);
		}
	}

	internal IReadOnlyDictionary<string, ClusterMemberState> InvalidMembers => memberStates.Where((KeyValuePair<string, ClusterMemberState> m) => m.Value.IsInvalid).ToDictionary((KeyValuePair<string, ClusterMemberState> m) => m.Key, (KeyValuePair<string, ClusterMemberState> m) => m.Value);

	public int Count => memberStates.Count;

	public ClusterMemberState this[string key] => memberStates[Verify.NotNull<string>(key)];

	public IEnumerable<string> Keys => memberStates.Keys;

	public IEnumerable<ClusterMemberState> Values => memberStates.Values;

	internal void SetPossiblyIncompleteReplicationState(ClusterReplicationStatus state)
	{
		if (replicationState != null)
		{
			throw new InvalidOperationException("Replication state attempted initialized twice");
		}
		replicationState = state;
	}

	internal void Add(string memberId, ClusterMemberState state)
	{
		if (memberStates.ContainsKey(Verify.NotNull<string>(memberId)))
		{
			throw new ArgumentException("Cluster member with id {0} already added.", memberId);
		}
		memberStates.Add(memberId, Verify.NotNull<ClusterMemberState>(state));
	}

	internal ClusterMemberState GetOrDefault(string memberid)
	{
		if (!memberStates.TryGetValue(Verify.NotNull<string>(memberid), out var value))
		{
			return null;
		}
		return value;
	}

	public IEnumerator<KeyValuePair<string, ClusterMemberState>> GetEnumerator()
	{
		return memberStates.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return memberStates.GetEnumerator();
	}

	public bool ContainsKey(string key)
	{
		return memberStates.ContainsKey(Verify.NotNull<string>(key));
	}

	public bool TryGetValue(string key, out ClusterMemberState value)
	{
		return memberStates.TryGetValue(Verify.NotNull<string>(key), out value);
	}

	internal void Add(string memberId, IndexingState state)
	{
		Add(memberId, new ClusterMemberState(state));
	}

	private void VerifyCompleteAndInSyncWithFetchedStates(ClusterReplicationStatus status)
	{
		HashSet<string> hashSet = new HashSet<string>(status.RequiredSynchronizationMembers.Union(status.PermittedLeaveBehindMembers));
		if (hashSet.Count < HeardOfMemberCount)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The replication state must be complete before being set here. {0} in sync and {1} left behind leaves {2} unique entries which are less than nodes have heard of: {3}", status.RequiredSynchronizationMembers.Count, status.PermittedLeaveBehindMembers.Count, hashSet.Count, HeardOfMemberCount));
		}
		if (memberStates.Keys.Intersect(hashSet).ToList().Count != memberStates.Keys.Count)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Not all members fetched status for are mentioned in the replication state. Replication state not complete: {0} - {1}", new object[2]
			{
				string.Join(",", memberStates.Keys),
				string.Join(",", hashSet)
			}));
		}
	}
}
