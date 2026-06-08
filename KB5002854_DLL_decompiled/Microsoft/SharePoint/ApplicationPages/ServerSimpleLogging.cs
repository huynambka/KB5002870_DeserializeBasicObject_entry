using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.ApplicationPages;

internal class ServerSimpleLogging : IServerSimpleLogging
{
	public void WriteLog(string eventName, Dictionary<string, object> customProperties, Guid correlationId)
	{
		SPSimpleUsageEventLog.WriteLog(eventName, customProperties, correlationId);
	}
}
