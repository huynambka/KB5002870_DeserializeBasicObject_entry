using System;
using System.Reflection;

namespace Microsoft.Office.ServiceInfrastructure.Definitions;

public static class OsiSettingsExtensions
{
	public static T GetValueByName<T>(this IOsiSettings settings, string settingName)
	{
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		if (settingName == null)
		{
			throw new ArgumentNullException("settingName");
		}
		foreach (PropertyInfo runtimeProperty in settings.GetType().GetRuntimeProperties())
		{
			if (string.Equals(runtimeProperty.Name, settingName, StringComparison.OrdinalIgnoreCase))
			{
				return (T)runtimeProperty.GetValue(settings);
			}
		}
		throw new ArgumentException("settingName '" + settingName + "'not found.");
	}

	public static T GetValueByBrsName<T>(this IOsiSettings settings, string brsSettingName)
	{
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		if (brsSettingName == null)
		{
			throw new ArgumentNullException("brsSettingName");
		}
		foreach (OsiSettingDefinition definedSetting in settings.DefinedSettings)
		{
			if (string.Equals(definedSetting.BrsSettingName, brsSettingName, StringComparison.OrdinalIgnoreCase))
			{
				return settings.GetValueByName<T>(definedSetting.SettingsAssemblyPropertyName);
			}
		}
		throw new ArgumentException("brsSettingName '" + brsSettingName + "'not found.");
	}
}
