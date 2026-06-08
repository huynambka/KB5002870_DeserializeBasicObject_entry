using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils.LogFront.ClientApi;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager.Util;

internal sealed class ClusterReplicationStateBuilder
{
	private readonly ILogMessageBuilder log;

	internal bool Altered { get; private set; }

	internal ISet<string> InSync { get; private set; }

	internal ISet<string> LeaveBehind { get; private set; }

	internal ClusterReplicationStateBuilder(ClusterReplicationStatus initialState, ILogMessageBuilder log)
	{
		InSync = new HashSet<string>();
		LeaveBehind = new HashSet<string>();
		this.log = log;
		if (initialState != null)
		{
			InSync.UnionWith(initialState.RequiredSynchronizationMembers ?? Enumerable.Empty<string>());
			LeaveBehind.UnionWith(initialState.PermittedLeaveBehindMembers ?? Enumerable.Empty<string>());
		}
	}

	public void AddInSync(string member)
	{
		if (InSync.Add(member))
		{
			log.Format("AddInSync", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\Util\\ClusterReplicationStateBuilder.cs", 39).Add("Member {0} added to sync set.", new object[1] { member });
			Altered = true;
		}
	}

	internal void RemoveInSync(string member)
	{
		if (InSync.Remove(member))
		{
			log.Format("RemoveInSync", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\Util\\ClusterReplicationStateBuilder.cs", 48).Add("Member {0} removed from sync set.", new object[1] { member });
			Altered = true;
		}
	}

	public void AddLeaveBehind(string member)
	{
		if (LeaveBehind.Add(member))
		{
			log.Format("AddLeaveBehind", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\Util\\ClusterReplicationStateBuilder.cs", 57).Add("Member {0} added to leave behind set.", new object[1] { member });
			Altered = true;
		}
	}

	public void RemoveLeaveBehind(string member)
	{
		if (LeaveBehind.Remove(member))
		{
			log.Format("RemoveLeaveBehind", "d:\\dbs\\el\\zlt\\dev\\search\\foundation\\SearchCore\\Clustering\\IndexClusterManager\\Util\\ClusterReplicationStateBuilder.cs", 66).Add("Member {0} removed from leave behind set.", new object[1] { member });
			Altered = true;
		}
	}

	internal ClusterReplicationStatus Build()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		return new ClusterReplicationStatus((IList<string>)new List<string>(InSync), (IList<string>)new List<string>(LeaveBehind));
	}
}
