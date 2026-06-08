using System;
using System.Globalization;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

public class OsiClusterSpecificSetting<T> : AOsiSetting<T>
{
	public override T CurrentValue
	{
		get
		{
			T value = default(T);
			if ((!base.BrsEnabled || !Config.TryGetOverride<T>(base.BrsName, out value)) && !Config.TryGetClusterSpecificValue<T>(base.BrsName, out value))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Cluster specific setting '{0}' not defined or of the wrong type.", new object[1] { base.BrsName });
				Log.TraceTag(5793684u, (LogCategory)389, Log.Level.Warning, text);
				throw new SettingNotDefinedException(text);
			}
			return value;
		}
		set
		{
			throw new InvalidOperationException("Cannot set value of OsiClusterSpecificSetting.CurrentValue");
		}
	}

	public OsiClusterSpecificSetting(string brsName, string name, string description, bool brsEnabled = true, bool iniEnabled = false, bool isSecret = false)
		: base(brsName, name, description, default(T), (string)null, brsEnabled, iniEnabled, isSecret)
	{
	}
}
