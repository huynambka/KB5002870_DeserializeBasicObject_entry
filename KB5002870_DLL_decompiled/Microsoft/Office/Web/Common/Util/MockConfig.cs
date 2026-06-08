using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.Util;

public class MockConfig : IConfig
{
	private readonly Dictionary<string, object> _settings;

	public MockConfig(Dictionary<string, object> settings)
	{
		_settings = settings;
	}

	public T GetValue<T>(string settingName, T defaultValue)
	{
		if (!_settings.TryGetValue(settingName, out var value))
		{
			return defaultValue;
		}
		return (T)value;
	}

	public T GetClusterSpecificValueWithFallback<T>(string settingName, T defaultValue)
	{
		return GetValue(settingName, defaultValue);
	}
}
