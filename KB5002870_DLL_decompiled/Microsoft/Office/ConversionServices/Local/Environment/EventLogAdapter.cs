using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Environment.Sharepoint;

namespace Microsoft.Office.ConversionServices.Local.Environment;

internal sealed class EventLogAdapter : IEventLogAdapter
{
	internal EventLogAdapter()
	{
	}

	void IEventLogAdapter.WriteEventTag(uint tag, EventId id, params object[] insertionData)
	{
		ULS.SendMappedEventTag(tag, UlsMapping.EventIdToUlsEventId(id), insertionData);
	}
}
