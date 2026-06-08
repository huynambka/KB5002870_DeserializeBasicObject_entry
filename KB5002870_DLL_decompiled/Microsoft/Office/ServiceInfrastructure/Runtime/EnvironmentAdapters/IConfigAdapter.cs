using System;
using System.Collections.Generic;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IConfigAdapter
{
	string DataDirectory { get; }

	string AppDirectory { get; }

	string CacheDirectory { get; }

	string WorkingDirectory { get; }

	string ServiceLocalDirectory { get; }

	bool SupportsSettingsUpdateNotifications { get; }

	bool ShouldRunAppWorkersAtLowPriority { get; }

	event EventHandler<EventArgs> SettingsUpdated;

	bool TryGetValue<T>(string settingName, out T value);

	bool TryGetClusterSpecificValue<T>(string settingName, out T value);

	bool TryGetClusterSpecificSettingNames(out IEnumerable<string> settingNames);

	bool SupportsConfigurationModification();

	void SetValue(string settingName, object value);

	bool IsProductionEnvironment();

	string GetNativeBinaryNameWithRequiredQualification(string binary);
}
