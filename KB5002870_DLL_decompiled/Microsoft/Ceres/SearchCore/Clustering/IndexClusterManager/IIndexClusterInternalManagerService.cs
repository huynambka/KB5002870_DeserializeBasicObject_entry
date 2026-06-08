using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.Admin.Clustering;
using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

internal interface IIndexClusterInternalManagerService : IIndexClusterManagerService
{
	void JoinCluster(string clusterName, string indexSystemName, string memberName, IClusterMember member);

	void LeaveCluster(string clusterName, IEnumerable<KeyValuePair<string, IClusterMember>> members);

	void TryUpdateMemberInfo(string clusterName, string memberName);

	IndexingState PollIndexingState(Cluster cluster, IClusterMember clusterMember);
}
