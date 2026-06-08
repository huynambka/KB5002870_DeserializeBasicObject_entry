using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.Indexes;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Services.Seeding;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember;

internal interface IIndexClusteringService : IClusterStateView, IClusterIndexStateListener, IMemberIssueReporter, IClusterMember, IJournalListener
{
	ISeedingService SeedingService { get; set; }

	IFileTransferSender FileTransferSender { get; set; }

	string IndexSystemName { get; set; }

	void UpdateMemberCount(int newMemberCount);
}
