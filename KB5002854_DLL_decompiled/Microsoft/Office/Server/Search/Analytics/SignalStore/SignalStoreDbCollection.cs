using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class SignalStoreDbCollection : ISignalStoreDbCollection
{
	private List<AbstractSignalStorePartitionCollection> StoreList { get; set; }

	public SignalStoreDbCollection(List<AbstractSignalStorePartitionCollection> storeList)
	{
		StoreList = storeList;
	}

	public IList<ISignalStorePartition> GetAllPartitions()
	{
		List<ISignalStorePartition> list = new List<ISignalStorePartition>();
		foreach (AbstractSignalStorePartitionCollection store in StoreList)
		{
			if (!store.IsFlighted)
			{
				continue;
			}
			foreach (ISignalStorePartition item in store)
			{
				if (item.IsValid)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public IList<ISignalStorePartition> GetPartitionsForSignal(AnalyticsSignal signal)
	{
		List<ISignalStorePartition> list = new List<ISignalStorePartition>();
		foreach (AbstractSignalStorePartitionCollection store in StoreList)
		{
			if (store.IsFlighted)
			{
				list.Add(store.GetDBInstance(signal));
			}
		}
		return list;
	}

	public IList<ISignalStorePartition> GetPartitionsForKey(ushort partitionBucket)
	{
		List<ISignalStorePartition> list = new List<ISignalStorePartition>();
		foreach (AbstractSignalStorePartitionCollection store in StoreList)
		{
			if (store.IsFlighted)
			{
				list.Add(store.GetDBInstance(partitionBucket));
			}
		}
		return list;
	}
}
