using Microsoft.Ceres.SearchCore.Services.Clustering;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal interface IJournalShipperWorkerFactory
{
	IJournalShipperWorker Create(ClusterMemberInfo clusterMember, int receiverId);
}
