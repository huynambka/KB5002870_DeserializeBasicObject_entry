using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class AnalyticsReportingStoreCollectionWrapper : AbstractSignalStorePartitionCollection
{
	internal override string Name => "ReportingDatabase";

	internal override bool IsFlighted => true;

	public AnalyticsReportingStoreCollectionWrapper(AnalyticsReportingStoreCollection analyticsReportingStoreColl)
	{
		base.signalStoreCollection = new List<ISignalStorePartition>();
		foreach (AnalyticsReportingStore item in (IEnumerable<AnalyticsReportingStore>)analyticsReportingStoreColl)
		{
			base.signalStoreCollection.Add(new AnalyticsReportingStoreWrapper(item));
		}
	}
}
