namespace Microsoft.Office.Project.Server.Library;

internal sealed class QueueSettingDefinition : SettingDefinition
{
	public static QueueSettingDefinition MaxDegreeOfConcurrency = new QueueSettingDefinition(QueueSettingKey.MaxDegreeOfConcurrency.ToString(), 1, 1, 10);

	public static QueueSettingDefinition QueueTimeout = new QueueSettingDefinition(QueueSettingKey.QueueTimeout.ToString(), 15, 5, 60);

	public static QueueSettingDefinition MsgRetryInterval = new QueueSettingDefinition(QueueSettingKey.MsgRetryInterval.ToString(), 1000, 0, 300000);

	public static QueueSettingDefinition SqlRetryInterval = new QueueSettingDefinition(QueueSettingKey.SqlRetryInterval.ToString(), 1000, 0, 60000);

	public static QueueSettingDefinition PeriodicTasksInterval = new QueueSettingDefinition(QueueSettingKey.PeriodicTasksInterval.ToString(), 10000, 500, 300000);

	public static QueueSettingDefinition MsgRetryLimit = new QueueSettingDefinition(QueueSettingKey.MsgRetryLimit.ToString(), 5, 0, 100);

	public static QueueSettingDefinition SqlRetryLimit = new QueueSettingDefinition(QueueSettingKey.SqlRetryLimit.ToString(), 5, 0, 100);

	public static QueueSettingDefinition CleanupSuccessAgeLimit = new QueueSettingDefinition(QueueSettingKey.CleanupSuccessAgeLimit.ToString(), 24, 1, int.MaxValue);

	public static QueueSettingDefinition CleanupNonSuccessAgeLimit = new QueueSettingDefinition(QueueSettingKey.CleanupNonSuccessAgeLimit.ToString(), 168, 1, int.MaxValue);

	public static QueueSettingDefinition SqlCommandTimeout = new QueueSettingDefinition(QueueSettingKey.SqlCommandTimeout.ToString(), 1800, 30, 86400);

	public static QueueSettingDefinition GrpRetryLimit = new QueueSettingDefinition(QueueSettingKey.GrpRetryLimit.ToString(), 5, 0, 100);

	public static QueueSettingDefinition EnablePerfMon = new QueueSettingDefinition(QueueSettingKey.EnablePerfMon.ToString(), 1, 0, 1);

	public static QueueSettingDefinition MaxConnections = new QueueSettingDefinition(QueueSettingKey.MaxConnections.ToString(), 10, 1, 50);

	public static QueueSettingDefinition NetTcpPort = new QueueSettingDefinition(QueueSettingKey.NetTcpPort.ToString(), 16002, 1, 65535);

	private QueueSettingDefinition(string name, int defaultValue, int minValue, int maxValue)
		: this(name, defaultValue, minValue, maxValue, isPrivate: false, isConst: false)
	{
	}

	private QueueSettingDefinition(string name, int defaultValue, int minValue, int maxValue, bool isPrivate, bool isConst)
		: base(name, defaultValue, minValue, maxValue, isPrivate, isConst)
	{
	}
}
