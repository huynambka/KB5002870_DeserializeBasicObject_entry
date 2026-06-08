using System.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal interface ITraceAggregator
{
	void SetEventParser(TraceEventParser parser);

	void ProvisionSchema(ILoggingProvider persist);

	void Flush(ILoggingProvider persist);

	void UpdateSettings(ILoggingProvider persist);
}
