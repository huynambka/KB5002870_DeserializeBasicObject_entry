using System.Collections.Generic;
using Microsoft.Office.Server.Search.Analytics;

namespace Microsoft.Office.Server.Search.lib.OM.Analytics;

public interface IContentSignalStoreClient
{
	void SendAnalyticsSignals(IList<AnalyticsSignal> signals);
}
