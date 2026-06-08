using System;

namespace Microsoft.Office.Web.Common;

public class WatchedClusterSpecificConfigSettingWithFallback<T> : WatchedConfigSetting<T>
{
	public WatchedClusterSpecificConfigSettingWithFallback(string settingName, T defaultValue)
		: base(settingName, defaultValue)
	{
	}

	public override void RefreshSetting()
	{
		base.Value = Config.GetClusterSpecificValueWithFallback(_settingName, _defaultValue);
	}
}
public class WatchedClusterSpecificConfigSettingWithFallback<TSetting, TValue> : WatchedConfigSetting<TSetting, TValue>
{
	public WatchedClusterSpecificConfigSettingWithFallback(string settingName, TSetting defaultSettingValue, Func<TSetting, TValue> transformation)
		: base(settingName, defaultSettingValue, transformation)
	{
	}

	protected override TSetting GetSettingValue()
	{
		return Config.GetClusterSpecificValueWithFallback(_settingName, _defaultSettingValue);
	}
}
