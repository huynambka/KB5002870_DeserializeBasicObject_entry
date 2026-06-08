using System;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

public abstract class AOsiSetting<T> : IOsiSetting<T>, IOsiSetting
{
	public string BrsName { get; private set; }

	public string CodeName { get; private set; }

	public string Description { get; private set; }

	public string DefaultValueString { get; private set; }

	public bool BrsEnabled { get; private set; }

	public bool IniEnabled { get; private set; }

	public bool IsSecret { get; private set; }

	public Type DataType => typeof(T);

	public T DefaultValue { get; private set; }

	public abstract T CurrentValue { get; set; }

	private event EventHandler<SettingChangedEventArgs> _onChanged;

	public virtual event EventHandler<SettingChangedEventArgs> OnChanged
	{
		add
		{
			_onChanged += value;
			Config.OnSettingChanged += Config_OnSettingChanged;
		}
		remove
		{
			_onChanged -= value;
			Config.OnSettingChanged -= Config_OnSettingChanged;
		}
	}

	public bool TryGetCurrentValue(out T value)
	{
		value = default(T);
		try
		{
			value = CurrentValue;
			return true;
		}
		catch (Exception e)
		{
			if (e.IsFatal())
			{
				throw;
			}
			return false;
		}
	}

	protected AOsiSetting(string brsName, string codeName, string description, T defaultValue, string defaultValueString, bool brsEnabled, bool iniEnabled, bool isSecret)
	{
		BrsName = brsName;
		CodeName = codeName;
		Description = description;
		DefaultValue = defaultValue;
		DefaultValueString = defaultValueString;
		BrsEnabled = brsEnabled;
		IniEnabled = iniEnabled;
		IsSecret = isSecret;
	}

	private void Config_OnSettingChanged(object sender, SettingChangedEventArgs e)
	{
		if (string.Equals(e.Name, BrsName, StringComparison.OrdinalIgnoreCase))
		{
			this._onChanged?.Invoke(this, e);
		}
	}
}
