using System;
using System.Globalization;
using System.Linq;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

public static class OsiSettingsExtensions
{
	public static IOsiSetting<T> GetSettingByName<T>(this IOsiSettings settings, string settingName)
	{
		if (settingName == null)
		{
			throw new ArgumentNullException("settingName");
		}
		IOsiSetting osiSetting = settings.DefinedSettings.FirstOrDefault((IOsiSetting currentSetting) => currentSetting.CodeName.Equals(settingName, StringComparison.OrdinalIgnoreCase));
		if (osiSetting == null)
		{
			throw new SettingNotDefinedException("settingName '" + settingName + "'not found.");
		}
		if (!(osiSetting is IOsiSetting<T> result))
		{
			throw new SettingNotDefinedException(string.Format(CultureInfo.InvariantCulture, "Setting was not of the requested type.  Requested Type: {0}, Setting Type: {1}", new object[2]
			{
				typeof(IOsiSetting<T>),
				osiSetting.GetType()
			}));
		}
		return result;
	}

	public static IOsiSetting<T> GetSettingByBrsName<T>(this IOsiSettings settings, string brsSettingName)
	{
		if (brsSettingName == null)
		{
			throw new ArgumentNullException("brsSettingName");
		}
		IOsiSetting osiSetting = settings.DefinedSettings.FirstOrDefault((IOsiSetting currentSetting) => currentSetting.BrsName.Equals(brsSettingName, StringComparison.OrdinalIgnoreCase));
		if (osiSetting == null)
		{
			throw new SettingNotDefinedException("brsSettingName '" + brsSettingName + "'not found.");
		}
		if (!(osiSetting is IOsiSetting<T> result))
		{
			throw new SettingNotDefinedException(string.Format(CultureInfo.InvariantCulture, "Setting was not of the requested type.  Requested Type: {0}, Setting Type: {1}", new object[2]
			{
				typeof(IOsiSetting<T>),
				osiSetting.GetType()
			}));
		}
		return result;
	}
}
