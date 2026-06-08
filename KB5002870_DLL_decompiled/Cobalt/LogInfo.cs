using System.Collections.Generic;

namespace Cobalt;

public abstract class LogInfo
{
	public string EventName { get; private set; }

	public Dictionary<string, object> LogProperties { get; protected set; }

	protected LogInfo(string eventName)
	{
		EventName = eventName;
	}
}
