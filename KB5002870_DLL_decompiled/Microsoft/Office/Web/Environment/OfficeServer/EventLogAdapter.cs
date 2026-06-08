using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.Web.Environment.OfficeServer;

public class EventLogAdapter : EventLogAdapterBase
{
	public override void WriteEventTag(uint tag, EventId id, params object[] insertionData)
	{
		ULS.SendMappedEventTag(tag, UlsMapping.EventIdToUlsEventId(id), insertionData);
	}
}
