using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.ApplicationPages;

internal interface IServerSimpleLogging
{
	void WriteLog(string eventName, Dictionary<string, object> customProperties, Guid correlationId);
}
