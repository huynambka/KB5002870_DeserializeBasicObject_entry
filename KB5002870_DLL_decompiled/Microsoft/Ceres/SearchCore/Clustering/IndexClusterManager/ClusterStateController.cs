using System;
using System.Collections.Generic;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal sealed class ClusterStateController
{
	private static readonly LogContext log = new LogContext(typeof(ClusterStateController));

	private readonly IIndexClusterInternalManagerService service;

	private readonly Dictionary<IClusterMember, int> knownClusterSequenceId;

	public ClusterStateController(IIndexClusterInternalManagerService service)
	{
		this.service = service;
		knownClusterSequenceId = new Dictionary<IClusterMember, int>();
	}

	internal bool ProcessCluster(Cluster cluster)
	{
		//IL_008c: Expected O, but got Unknown
		bool result = true;
		List<KeyValuePair<string, IClusterMember>> list = null;
		foreach (KeyValuePair<string, IClusterMember> member in cluster.Members)
		{
			IClusterMember value = member.Value;
			if (!knownClusterSequenceId.TryGetValue(value, out var value2))
			{
				knownClusterSequenceId[value] = -1;
				value2 = -1;
			}
			if (value2 == cluster.SequenceId)
			{
				continue;
			}
			try
			{
				value.ClusterStateUpdated((IEnumerable<ClusterMemberInfo>)cluster.MemberInfos.Values, cluster.Primary, cluster.ReplicationStatus);
				knownClusterSequenceId[value] = cluster.SequenceId;
			}
			catch (StaleServiceReferenceException ex)
			{
				StaleServiceReferenceException ex2 = ex;
				ULS.SendTraceTag(2397957u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE("Failed updating cluster state for member " + member.Key + ". Will be removed from the cluster.", (Exception)(object)ex2));
				if (list == null)
				{
					list = new List<KeyValuePair<string, IClusterMember>>();
				}
				result = false;
				list.Add(member);
				knownClusterSequenceId.Remove(value);
			}
			catch (Exception ex3)
			{
				result = false;
				ULS.SendTraceTag(2397958u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.FormatE($"Error sending cluster state to {member.Key}. Primary={cluster.Primary}. Will retry later.", ex3));
			}
		}
		if (list != null)
		{
			service.LeaveCluster(cluster.ClusterName, list.ToArray());
		}
		return result;
	}
}
