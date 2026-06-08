using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IEventLogAdapter
{
	void WriteEventTag(uint tag, EventId id, params object[] insertionData);
}
