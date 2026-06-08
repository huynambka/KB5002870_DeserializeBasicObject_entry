using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Library;

internal class EventServiceSettings : Settings<EventServiceSettingDefinition>
{
	public int NetTcpPort => _settingValues[EventServiceSettingKey.NetTcpPort.ToString()];

	public EventServiceSettings(IEnumerable<KeyValuePair<string, int>> eventServiceSettingValues)
		: base(eventServiceSettingValues)
	{
		SanityChecks();
	}

	protected override void SanityChecks()
	{
	}
}
