using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Library;

internal class QueueSettings : Settings<QueueSettingDefinition>
{
	public int MaxDegreeOfConcurrency => _settingValues[QueueSettingKey.MaxDegreeOfConcurrency.ToString()];

	public int SqlRetryLimit => _settingValues[QueueSettingKey.SqlRetryLimit.ToString()];

	public int SqlRetryInterval => _settingValues[QueueSettingKey.SqlRetryInterval.ToString()];

	public int QueueTimeout => _settingValues[QueueSettingKey.QueueTimeout.ToString()];

	public int PeriodicTasksInterval => _settingValues[QueueSettingKey.PeriodicTasksInterval.ToString()];

	public bool BlockCorrelationOnFailure => false;

	public bool EnablePerfMon => _settingValues[QueueSettingKey.EnablePerfMon.ToString()] == 1;

	public int CleanupSuccessAgeLimit => _settingValues[QueueSettingKey.CleanupSuccessAgeLimit.ToString()];

	public int CleanupNonSuccessAgeLimit => _settingValues[QueueSettingKey.CleanupNonSuccessAgeLimit.ToString()];

	public int OneHundredYears => 52704000;

	public int UnblockLimit => 1;

	public int SqlCommandTimeout => _settingValues[QueueSettingKey.SqlCommandTimeout.ToString()];

	public int MessageRetryLimit => _settingValues[QueueSettingKey.MsgRetryLimit.ToString()];

	public int GroupRetryLimit => _settingValues[QueueSettingKey.GrpRetryLimit.ToString()];

	public int MessageRetryInterval => _settingValues[QueueSettingKey.MsgRetryInterval.ToString()];

	public int MaxConnections => _settingValues[QueueSettingKey.MaxConnections.ToString()];

	public int NetTcpPort => _settingValues[QueueSettingKey.NetTcpPort.ToString()];

	public QueueSettings(IEnumerable<KeyValuePair<string, int>> queueSettingValues)
		: base(queueSettingValues)
	{
		SanityChecks();
	}

	protected override void SanityChecks()
	{
	}
}
