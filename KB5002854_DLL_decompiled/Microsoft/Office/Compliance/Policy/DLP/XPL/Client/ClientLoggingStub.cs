using System.Diagnostics;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

internal class ClientLoggingStub : IClientLoggingService
{
	public void SendTraceTag(uint tag, string category, TraceEventType eventType, string message, params object[] messageArgs)
	{
	}

	public void ShipAssertTag(uint tag, string category, bool condition, string message, params object[] messageArgs)
	{
	}
}
