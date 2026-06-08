using System;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

public class OsiBrsSetting<T> : AOsiSetting<T>
{
	public override T CurrentValue
	{
		get
		{
			T value = default(T);
			if ((!base.IniEnabled || !Config.TryGetValue<T>(base.BrsName, out value)) && (!base.BrsEnabled || !Config.TryGetOverride<T>(base.BrsName, out value)))
			{
				if (typeof(T).Equals(typeof(string)))
				{
					return (T)(object)ConfigHelper.ProcessValueString(base.DefaultValue);
				}
				return base.DefaultValue;
			}
			return value;
		}
		set
		{
			throw new InvalidOperationException("Cannot set value of OsiBrsSetting.CurrentValue");
		}
	}

	public OsiBrsSetting(string brsName, string codeName, string description, T defaultValue, string defaultValueString, bool brsEnabled = true, bool iniEnabled = false, bool isSecret = false)
		: base(brsName, codeName, description, defaultValue, defaultValueString, brsEnabled, iniEnabled, isSecret)
	{
	}
}
