using System;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember.ProgressTracking;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;
using Microsoft.Ceres.SearchCore.Utils.Storage;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember;

internal interface IIndexClusteringServiceFactory
{
	IIndexClusteringService CreateIndexClusteringService(Action clusterStateUpdated, string name, string clusterName, int physicalIndexPartitionOrdinal, string indexSystemName, IndexSystemType indexSystemType, int indexSystemOrdinal, int indexSequence, int memberCount, ClusterMemberInfo info, IJournal journal, ProgressTracker progressTracker, ISeedingService seedingService, IFileTransferSender fileTransferSender, ISeedIo stream, IFileLookup fileLookup, IIndexClusteringMemberFlighting flighting);
}
