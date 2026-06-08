using System.Diagnostics;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

public interface IClientLoggingService
{
	void SendTraceTag(uint tag, string category, TraceEventType eventType, string message, params object[] messageArgs);

	void ShipAssertTag(uint tag, string category, bool condition, string message, params object[] messageArgs);
}
