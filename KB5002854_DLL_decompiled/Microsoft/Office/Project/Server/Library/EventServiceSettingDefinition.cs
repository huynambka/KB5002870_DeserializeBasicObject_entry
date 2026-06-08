namespace Microsoft.Office.Project.Server.Library;

internal sealed class EventServiceSettingDefinition : SettingDefinition
{
	public static EventServiceSettingDefinition NetTcpPort = new EventServiceSettingDefinition(EventServiceSettingKey.NetTcpPort.ToString(), 16003, 1, 65535);

	private EventServiceSettingDefinition(string name, int defaultValue, int minValue, int maxValue)
		: this(name, defaultValue, minValue, maxValue, isPrivate: false, isConst: false)
	{
	}

	private EventServiceSettingDefinition(string name, int defaultValue, int minValue, int maxValue, bool isPrivate, bool isConst)
		: base(name, defaultValue, minValue, maxValue, isPrivate, isConst)
	{
	}
}
