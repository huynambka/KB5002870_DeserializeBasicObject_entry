namespace Microsoft.Office.Project.Server.Library;

internal sealed class PCSSettingDefinition : SettingDefinition
{
	public static PCSSettingDefinition MaximumWorkersCount = new PCSSettingDefinition(PCSSettingKey.MaximumWorkersCount.ToString(), 200, 50, int.MaxValue);

	public static PCSSettingDefinition EditingSessionTimeout = new PCSSettingDefinition(PCSSettingKey.EditingSessionTimeout.ToString(), 900000, 300000, 5400000);

	public static PCSSettingDefinition MaximumSessionsPerUser = new PCSSettingDefinition(PCSSettingKey.MaximumSessionsPerUser.ToString(), 25, 1, 1000);

	public static PCSSettingDefinition CachePersistence = new PCSSettingDefinition(PCSSettingKey.CachePersistence.ToString(), 604800000, 0, 1814000000);

	public static PCSSettingDefinition MinimumMemoryRequired = new PCSSettingDefinition(PCSSettingKey.MinimumMemoryRequired.ToString(), 250000000, 100000000, int.MaxValue);

	public static PCSSettingDefinition MaximumSessionLength = new PCSSettingDefinition(PCSSettingKey.MaximumSessionLength.ToString(), 50400000, 50400000, 50400000, isPrivate: true, isConst: true);

	public static PCSSettingDefinition RequestTimeLimits = new PCSSettingDefinition(PCSSettingKey.RequestTimeLimits.ToString(), 450000, 60000, int.MaxValue);

	public static PCSSettingDefinition ResponseSizeLimits = new PCSSettingDefinition(PCSSettingKey.ResponseSizeLimits.ToString(), 214748364, 1000000, 214748364);

	public static PCSSettingDefinition MaximumProjectSize = new PCSSettingDefinition(PCSSettingKey.MaximumProjectSize.ToString(), int.MaxValue, 20000000, int.MaxValue);

	public static PCSSettingDefinition NetTcpPort = new PCSSettingDefinition(PCSSettingKey.NetTcpPort.ToString(), 16001, 1, 65535);

	private PCSSettingDefinition(string name, int defaultValue, int minValue, int maxValue)
		: this(name, defaultValue, minValue, maxValue, isPrivate: false, isConst: false)
	{
	}

	private PCSSettingDefinition(string name, int defaultValue, int minValue, int maxValue, bool isPrivate, bool isConst)
		: base(name, defaultValue, minValue, maxValue, isPrivate, isConst)
	{
	}
}
