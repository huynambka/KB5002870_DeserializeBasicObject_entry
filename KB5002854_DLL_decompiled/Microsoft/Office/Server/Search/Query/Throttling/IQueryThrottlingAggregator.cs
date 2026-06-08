using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal interface IQueryThrottlingAggregator
{
	void SetEventParser(TraceEventParser eventParser);

	void Update();
}
