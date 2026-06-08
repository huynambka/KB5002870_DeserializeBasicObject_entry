using System;

namespace Microsoft.Office.Web.Common;

public class WatchedConfigSettingWithClusterFallback<T> : WatchedConfigSetting<T>
{
	public WatchedConfigSettingWithClusterFallback(string settingName, T defaultValue)
		: base(settingName, defaultValue)
	{
	}

	public override void RefreshSetting()
	{
		base.Value = Config.GetSettingWithClusterFallback(_settingName, _defaultValue);
	}
}
public class WatchedConfigSettingWithClusterFallback<TSetting, TValue> : WatchedConfigSetting<TSetting, TValue>
{
	public WatchedConfigSettingWithClusterFallback(string settingName, TSetting defaultSettingValue, Func<TSetting, TValue> transformation)
		: base(settingName, defaultSettingValue, transformation)
	{
	}

	protected override TSetting GetSettingValue()
	{
		return Config.GetSettingWithClusterFallback(_settingName, _defaultSettingValue);
	}
}
