using System;
using System.Collections.Generic;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

internal interface ISystemHealthLogger2 : ISystemHealthLogger
{
	void LogSystemHealth(string activityName, SystemHealthCompletionType completionType, TimeSpan duration, Dictionary<string, string> message);
}
