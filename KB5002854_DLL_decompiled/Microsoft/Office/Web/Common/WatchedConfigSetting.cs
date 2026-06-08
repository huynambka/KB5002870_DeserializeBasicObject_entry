using System;
using System.Threading;

namespace Microsoft.Office.Web.Common;

public class WatchedConfigSetting<T> : IDisposable
{
	protected readonly string _settingName;

	protected readonly T _defaultValue;

	private volatile int _disposed;

	public T Value { get; protected set; }

	public WatchedConfigSetting(string settingName, T defaultValue)
	{
		_settingName = settingName;
		_defaultValue = defaultValue;
		RefreshSetting();
		Config.OnSettingChanged += Config_OnSettingChanged;
	}

	private void Config_OnSettingChanged(object sender, SettingChangedEventArgs e)
	{
		if (e.Name.Equals(_settingName, StringComparison.OrdinalIgnoreCase))
		{
			RefreshSetting();
		}
	}

	public virtual void RefreshSetting()
	{
		Value = Config.GetValue(_settingName, _defaultValue);
	}

	public void Dispose()
	{
		if (Interlocked.Exchange(ref _disposed, 1) == 0)
		{
			Config.OnSettingChanged -= Config_OnSettingChanged;
		}
	}
}
public class WatchedConfigSetting<TSetting, TValue> : IDisposable
{
	protected readonly string _settingName;

	protected readonly TSetting _defaultSettingValue;

	protected readonly Func<TSetting, TValue> _transformation;

	private volatile int _disposed;

	public TValue Value { get; protected set; }

	public WatchedConfigSetting(string settingName, TSetting defaultSettingValue, Func<TSetting, TValue> transformation)
	{
		_settingName = settingName;
		_defaultSettingValue = defaultSettingValue;
		_transformation = transformation;
		RefreshSetting();
		Config.OnSettingChanged += Config_OnSettingChanged;
	}

	private void Config_OnSettingChanged(object sender, SettingChangedEventArgs e)
	{
		if (e.Name.Equals(_settingName, StringComparison.OrdinalIgnoreCase))
		{
			RefreshSetting();
		}
	}

	public void RefreshSetting()
	{
		TSetting settingValue = GetSettingValue();
		Value = _transformation(settingValue);
	}

	protected virtual TSetting GetSettingValue()
	{
		return Config.GetValue(_settingName, _defaultSettingValue);
	}

	public void Dispose()
	{
		if (Interlocked.Exchange(ref _disposed, 1) == 0)
		{
			Config.OnSettingChanged -= Config_OnSettingChanged;
		}
	}
}
