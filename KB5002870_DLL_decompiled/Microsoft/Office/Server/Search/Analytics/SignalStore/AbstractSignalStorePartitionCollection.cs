using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal abstract class AbstractSignalStorePartitionCollection : IEnumerable<ISignalStorePartition>, IEnumerable
{
	internal List<ISignalStorePartition> signalStoreCollection { get; set; }

	internal abstract bool IsFlighted { get; }

	internal abstract string Name { get; }

	internal virtual ISignalStorePartition GetDBInstance(ushort partitionBucket, bool refreshIfNeeded = true)
	{
		return GetFirstPartition();
	}

	internal virtual ISignalStorePartition GetDBInstance(AnalyticsSignal signal, bool refreshIfNeeded = true)
	{
		return GetFirstPartition();
	}

	protected ISignalStorePartition GetFirstPartition()
	{
		foreach (ISignalStorePartition item in signalStoreCollection)
		{
			if (item.IsValid)
			{
				return item;
			}
		}
		return null;
	}

	public virtual IEnumerator<ISignalStorePartition> GetEnumerator()
	{
		return signalStoreCollection.Where((ISignalStorePartition partition) => partition.IsValid).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
