using System;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class EventLogAdapterBase : IEventLogAdapter
{
	public virtual void WriteEventTag(uint tag, EventId id, params object[] insertionData)
	{
		throw new NotImplementedException();
	}
}
