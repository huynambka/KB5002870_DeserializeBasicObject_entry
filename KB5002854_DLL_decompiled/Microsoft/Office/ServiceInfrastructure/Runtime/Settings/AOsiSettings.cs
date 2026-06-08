using System;
using System.Collections.Generic;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

public abstract class AOsiSettings : IOsiSettings
{
	public abstract IEnumerable<IOsiSetting> DefinedSettings { get; }

	private event EventHandler<SettingChangedEventArgs> _onChanged;

	public virtual event EventHandler<SettingChangedEventArgs> OnChanged
	{
		add
		{
			if (this._onChanged == null)
			{
				foreach (IOsiSetting definedSetting in DefinedSettings)
				{
					definedSetting.OnChanged += AnySetting_OnSettingChanged;
				}
			}
			_onChanged += value;
		}
		remove
		{
			_onChanged -= value;
			if (this._onChanged != null)
			{
				return;
			}
			foreach (IOsiSetting definedSetting in DefinedSettings)
			{
				definedSetting.OnChanged -= AnySetting_OnSettingChanged;
			}
		}
	}

	private void AnySetting_OnSettingChanged(object sender, SettingChangedEventArgs e)
	{
		this._onChanged?.Invoke(this, e);
	}
}
