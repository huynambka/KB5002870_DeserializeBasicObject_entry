using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.BackEnd.DataWarehouse;

[Guid("59EC0B12-B6E0-4ccb-9E1A-D54362316BC1")]
public interface ISettingsService
{
	event EventHandler<SettingEventArgs> SettingChanged;

	void SetSetting(string settingContext, SettingsScope scope, string settingName, object settingValue);

	object GetSetting(string settingContext, SettingsScope scope, string settingName);

	Setting[] EnumerateSettings(string settingContext, SettingsScope scope);

	string[] EnumerateSubContexts(string settingContext, SettingsScope scope);
}
