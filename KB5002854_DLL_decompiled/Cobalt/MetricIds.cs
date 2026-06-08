namespace Cobalt;

public static class MetricIds
{
	public static class BxStore
	{
		public const string ChangeQueriedIndexEntries = "BxStore.ChangeQueriedIndexEntries";

		public const string QueryCount = "BxStore.QueryCount";

		public const string ChangeQueriedIndexBytes = "BxStore.ChangeQueriedIndexBytes";

		public const string ChangeQueriedBlobs = "BxStore.ChangeQueriedBlobs";

		public const string ChangeQueriedBlobBytes = "BxStore.ChangeQueriedBlobBytes";

		public const string ChangeQueriedTotalBytes = "BxStore.ChangeQueriedTotalBytes";

		public const string ReadIndexEntries = "BxStore.ReadIndexEntries";

		public const string ReadIndexEntriesNotFound = "BxStore.ReadIndexEntriesNotFound";

		public const string ReadIndexBlobs = "BxStore.ReadIndexBlobs";

		public const string ReadIndexBlobBytes = "BxStore.ReadIndexBlobBytes";

		public const string ReadBlobCollectionInfoEntriesNotFound = "BxStore.ReadBlobCollectionInfoEntriesNotFound";

		public const string ReadBlobCollectionInfoEntries = "BxStore.ReadBlobCollectionInfoEntries";

		public const string ReadBlobs = "BxStore.ReadBlobs";

		public const string ReadBlobsNotFound = "BxStore.ReadBlobsNotFound";

		public const string ReadBlobBytes = "BxStore.ReadBlobsBytes";

		public const string UpdateCount = "BxStore.UpdateCount";

		public const string WrittenBlobs = "BxStore.WrittenBlobs";

		public const string WrittenBlobBytes = "BxStore.WrittenBlobsBytes";

		public const string WrittenBlobCollectionInfoEntries = "BxStore.WrittenBlobCollectionInfoEntries";

		public const string WrittenIndexEntries = "BxStore.WrittenIndexEntries";

		public const string WrittenIndexBlobBytes = "BxStore.WrittenIndexBlobBytes";

		public const string DeletedBlobs = "BxStore.DeletedBlobs";

		public const string CommitedMultiSessionBlobs = "BxStore.CommitedMultiSessionBlobs";

		public const string BTreeNodeReads = "BxStore.BTreeNodeReads";

		public const string BTreeNodeReadsNotFound = "BxStore.BTreeNodeReadsNotFound";

		public const string BTreeNodeRootReads = "BxStore.BTreeNodeRootReads";

		public const string BTreeNodeRootReadsNotFound = "BxStore.BTreeNodeRootReadsNotFound";

		public const string BTreeNodesAdded = "BxStore.BTreeNodesAdded";

		public const string BTreeNodesBytesAdded = "BxStore.BTreeNodesBytesAdded";

		public const string BTreeNodesUpdated = "BxStore.BTreeNodesUpdated";

		public const string BTreeNodesBytesUpdated = "BxStore.BTreeNodesBytesUpdated";

		public const string BTreeNodesDeleted = "BxStore.BTreeNodesDeleted";

		public const string BTreeNodeRootWrites = "BxStore.BTreeNodeRootWrites";
	}

	public static class BlobAggregator
	{
		public const string HostBlobBytesRead = "BlobAggregator.HostBlobBytesRead";

		public const string HostBlobBytesUsed = "BlobAggregator.HostBlobBytesUsed";

		public const string ContainedBlobsAdded = "BlobAggregator.ContainedBlobsAdded";

		public const string ContainedBlobsBytesAdded = "BlobAggregator.ContainedBlobsBytesAdded";

		public const string ContainedBlobsUpdated = "BlobAggregator.ContainedBlobsUpdated";

		public const string ContainedBlobsBytesUpdated = "BlobAggregator.ContainedBlobsBytesUpdated";

		public const string ContainedBlobsDeleted = "BlobAggregator.ContainedBlobsDeleted";

		public const string ContainedBlobsBytesDeleted = "BlobAggregator.ContainedBlobsBytesDeleted";

		public const string ContainedBlobsRewritten = "BlobAggregator.ContainedBlobsRewritten";

		public const string ContainedBlobsBytesRewritten = "BlobAggregator.ContainedBlobsBytesRewritten";
	}

	public static class HostBlobStore
	{
		public const string QueryCount = "HostBlobStore.QueryCount";

		public const string ChangeQueriedBlobs = "HostBlobStore.ChangeQueriedBlobs";

		public const string ChangeQueriedBlobBytes = "HostBlobStore.ChangeQueriedBlobBytes";

		public const string ReadBlobs = "HostBlobStore.ReadBlobs";

		public const string ReadBlobsNotFound = "HostBlobStore.ReadBlobsNotFound";

		public const string ReadBlobsBytes = "HostBlobStore.ReadBlobsBytes";

		public const string UpdateCount = "HostBlobStore.UpdateCount";

		public const string WrittenBlobs = "HostBlobStore.WrittenBlobs";

		public const string WrittenBlobsBytes = "HostBlobStore.WrittenBlobsBytes";

		public const string DeletedBlobs = "HostBlobStore.DeletedBlobs";

		public const string CommittedMultiSessionUpdateBlobs = "HostBlobStore.CommittedMultiSessionUpdateBlobs";
	}

	public static class LocalHostBlobStore
	{
		public const string QueryCount = "LocalHostBlobStore.QueryCount";

		public const string ChangeQueriedBlobs = "LocalHostBlobStore.ChangeQueriedBlobs";

		public const string ChangeQueriedBlobBytes = "LocalHostBlobStore.ChangeQueriedBlobBytes";

		public const string ReadBlobs = "LocalHostBlobStore.ReadBlobs";

		public const string ReadBlobsNotFound = "LocalHostBlobStore.ReadBlobsNotFound";

		public const string ReadBlobBytes = "LocalHostBlobStore.ReadBlobsBytes";

		public const string UpdateCount = "LocalHostBlobStore.UpdateCount";

		public const string WrittenBlobs = "LocalHostBlobStore.WrittenBlobs";

		public const string WrittenBlobBytes = "LocalHostBlobStore.WrittenBlobsBytes";

		public const string DeletedBlobs = "LocalHostBlobStore.DeletedBlobs";

		public const string CommittedMultiSessionUpdateBlobs = "LocalHostBlobStore.CommittedMultiSessionUpdateBlobs";
	}

	public static class AbsBlobStore
	{
		public const string GetBlobsElapsedTime = "AbsBlobStore.GetBlobsElapsedTime";

		public const string GetBlobsExecutionTime = "AbsBlobStore.GetBlobsExecutionTime";

		public const string GetBlobsAwaitTime = "AbsBlobStore.GetBlobsAwaitTime";

		public const string WriteBlobsElapsedTime = "AbsBlobStore.WriteBlobsElapsedTime";

		public const string WriteBlobsExecutionTime = "AbsBlobStore.WriteBlobsExecutionTime";

		public const string WriteBlobsAwaitTime = "AbsBlobStore.WriteBlobsAwaitTime";

		public const string GetBlobsBytesSuccess = "AbsBlobStore.GetBlobsBytesSuccess";

		public const string GetBytesSavedByCompression = "AbsBlobStore.GetBytesSavedByCompression";

		public const string WriteBlobsBytesSuccess = "AbsBlobStore.WriteBlobsBytesSuccess";

		public const string GetBlobsCount = "AbsBlobStore.GetBlobsCount";

		public const string WriteBlobsCount = "AbsBlobStore.WriteBlobsCount";

		public const string DeleteBlobsCount = "AbsBlobStore.DeleteBlobsCount";
	}

	public static class Coauth
	{
		public const string NumberOfEditors = "Coauth.NumberOfEditors";

		public const string EditorsTableCommitCount = "Coauth.EditorsTableCommitCount";
	}
}
