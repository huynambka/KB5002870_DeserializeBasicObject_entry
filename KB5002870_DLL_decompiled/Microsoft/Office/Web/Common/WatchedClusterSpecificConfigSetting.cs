using System;

namespace Microsoft.Office.Web.Common;

public class WatchedClusterSpecificConfigSetting<T> : WatchedConfigSetting<T>
{
	public WatchedClusterSpecificConfigSetting(string settingName, T defaultValue)
		: base(settingName, defaultValue)
	{
	}

	public override void RefreshSetting()
	{
		base.Value = Config.GetClusterSpecificValue(_settingName, _defaultValue);
	}
}
public class WatchedClusterSpecificConfigSetting<TSetting, TValue> : WatchedConfigSetting<TSetting, TValue>
{
	public WatchedClusterSpecificConfigSetting(string settingName, TSetting defaultSettingValue, Func<TSetting, TValue> transformation)
		: base(settingName, defaultSettingValue, transformation)
	{
	}

	protected override TSetting GetSettingValue()
	{
		return Config.GetClusterSpecificValue(_settingName, _defaultSettingValue);
	}
}
