using System;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class PartitionSplitState
{
	public readonly Guid SSAID;

	public readonly Guid CrawlStoreID;

	public readonly int MasterPartitionID;

	public readonly int PartitionID;

	public readonly int NewPartitionID;

	public readonly int AccessHashMask;

	public bool SplitComplete;

	public PartitionSplitState(Guid ssaID, Guid crawlStoreID, int masterPartitionID, int partitionID, int newPartitionID, int accessHashMask, bool splitComplete)
	{
		SSAID = ssaID;
		CrawlStoreID = crawlStoreID;
		MasterPartitionID = masterPartitionID;
		PartitionID = partitionID;
		NewPartitionID = newPartitionID;
		AccessHashMask = accessHashMask;
		SplitComplete = splitComplete;
	}
}
