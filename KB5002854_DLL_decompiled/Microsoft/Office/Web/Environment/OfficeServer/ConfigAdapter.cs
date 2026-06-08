using System;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Web.Environment.OfficeServer;

public class ConfigAdapter : ConfigAdapterBase
{
	public override bool ShouldRunAppWorkersAtLowPriority => (int)SPServer.LocalServerRole == 4;

	public override bool SupportsSettingsUpdateNotifications => false;

	public override string GetNativeBinaryNameWithRequiredQualification(string binary)
	{
		return binary;
	}

	public override bool IsProductionEnvironment()
	{
		return true;
	}

	public override bool SupportsConfigurationModification()
	{
		return false;
	}

	public override bool TryGetClusterSpecificValue<T>(string settingName, out T value)
	{
		value = default(T);
		return false;
	}

	public override bool TryGetValue<T>(string settingName, out T value)
	{
		if (string.IsNullOrEmpty(settingName))
		{
			throw new ArgumentNullException("settingName");
		}
		Log.TraceTag(864726u, (LogCategory)389, Log.Level.Verbose, "Trying to get setting {0}", settingName);
		value = default(T);
		if (!DefaultOfficeServerSettings.SettingsDictionary.TryGetValue(settingName, out var value2))
		{
			Log.TraceTag(864727u, (LogCategory)389, Log.Level.Verbose, "Tried to obtain setting {0} but it does not exist in the list of known settings for this environment.", settingName);
			return false;
		}
		if (!(value2.Value is T))
		{
			Log.ShipAssertTag(864728u, (LogCategory)389, false, "Tried to obtain setting {0} but it was not of the specified type.  Expected {1}, Called with {2}.", settingName, value2.Value.GetType().ToString(), typeof(T).ToString());
			return false;
		}
		value = (T)value2.Value;
		string text = value as string;
		if (!string.IsNullOrEmpty(text))
		{
			text = ConfigHelper.ProcessValueString(text);
			value = (T)(object)text;
		}
		return true;
	}
}
