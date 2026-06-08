using System;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface IConfigAdapter2 : IConfigAdapter
{
	DateTime? EffectiveConfigurationTime { get; }

	event EventHandler<SettingChangedEventArgs> OnSettingChanged;

	Type GetTypeOfSetting(string settingName);

	bool TryGetOverride<T>(string settingName, out T value);
}
