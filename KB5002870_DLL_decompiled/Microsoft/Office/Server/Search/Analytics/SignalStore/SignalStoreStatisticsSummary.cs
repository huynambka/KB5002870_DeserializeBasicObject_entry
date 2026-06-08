using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class SignalStoreStatisticsSummary
{
	public List<SignalStoreStatistics> SignalStoreStatisticsList { get; private set; }

	public int NumberOfLinksStores { get; private set; }

	public SignalStoreStatistics AggregatedSignalStoreStatistics { get; private set; }

	public SignalStoreStatisticsSummary()
	{
		SignalStoreStatisticsList = new List<SignalStoreStatistics>();
		NumberOfLinksStores = 0;
		AggregatedSignalStoreStatistics = new SignalStoreStatistics("Aggregated");
	}

	public void AddToList(SignalStoreStatistics signalStoreStats)
	{
		SignalStoreStatisticsList.Add(signalStoreStats);
		AggregatedSignalStoreStatistics.AddValues(signalStoreStats);
		NumberOfLinksStores++;
	}
}
