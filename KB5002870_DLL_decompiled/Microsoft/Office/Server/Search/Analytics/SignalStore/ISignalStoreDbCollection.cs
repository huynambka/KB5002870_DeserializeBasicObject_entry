using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal interface ISignalStoreDbCollection
{
	IList<ISignalStorePartition> GetAllPartitions();

	IList<ISignalStorePartition> GetPartitionsForSignal(AnalyticsSignal signal);

	IList<ISignalStorePartition> GetPartitionsForKey(ushort partitionBucket);
}
