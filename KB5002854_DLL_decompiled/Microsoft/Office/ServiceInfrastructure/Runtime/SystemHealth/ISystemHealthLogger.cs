using System.Collections.Generic;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

public interface ISystemHealthLogger
{
	void LogSystemHealth(Dictionary<string, string> message);

	void LogInitialized(string activityName);

	void LogCanceled(string activityName);
}
