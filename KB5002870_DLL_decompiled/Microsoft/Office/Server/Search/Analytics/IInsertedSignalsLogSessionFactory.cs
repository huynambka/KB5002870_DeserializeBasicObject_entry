using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Analytics;

internal interface IInsertedSignalsLogSessionFactory
{
	InsertedSignalsLogSession CreateLogSession(IEnumerable<AnalyticsSignal> signal);
}
