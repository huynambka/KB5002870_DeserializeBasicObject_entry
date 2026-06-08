namespace Microsoft.Office.Web.Common.Util;

public interface IConfig
{
	T GetValue<T>(string settingName, T defaultValue);

	T GetClusterSpecificValueWithFallback<T>(string settingName, T defaultValue);
}
