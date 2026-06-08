using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector;

public static class ULSHelper
{
	public static void LogETWCrawlMonitoring(string csCorrelationId, int protocolHandlerTime, int repositoryTime, int threadWaitingTime, int numGetRequests, int numPostRequests)
	{
		ULSEvent.eventCrawlMonitoring.Send(csCorrelationId, 2, protocolHandlerTime, 1, repositoryTime, 3, threadWaitingTime, numGetRequests, numPostRequests);
	}
}
