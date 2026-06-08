using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Web.Common.RequestPipe;

[DataContract]
public class AppSettings : IAppSettings
{
	[DataMember]
	private Dictionary<string, string> _settings;

	public AppSettings()
	{
		_settings = new Dictionary<string, string>();
	}

	public AppSettings(Dictionary<string, string> settings)
	{
		_settings = settings;
	}

	public bool TryGetValue<T>(string settingName, ref T value)
	{
		if (string.IsNullOrEmpty(settingName))
		{
			throw new ArgumentNullException("settingName");
		}
		try
		{
			if (!_settings.TryGetValue(settingName.ToLowerInvariant(), out var value2))
			{
				return false;
			}
			value = (T)((IConvertible)value2).ToType(typeof(T), (IFormatProvider)CultureInfo.InvariantCulture);
			return true;
		}
		catch (InvalidCastException)
		{
			Log.TraceTag(946156920u, (LogCategory)684, Log.Level.Warning, "Type for setting {0} in configuration file does not match requested type {1}", settingName, typeof(T).ToString());
		}
		return false;
	}

	public void AddSetting<T>(string settingName, T value)
	{
		string value2 = ((IConvertible)(object)value).ToString();
		_settings[settingName.ToLowerInvariant()] = value2;
	}

	public void AddSettingsList(string configKey)
	{
		string value = Config.GetValue<string>(configKey, null);
		if (string.IsNullOrEmpty(value))
		{
			return;
		}
		string[] array = value.Split(',');
		foreach (string text in array)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			string[] array2 = text.Split('=');
			if (array2.Length != 2)
			{
				Log.ShipAssertTag(946156921u, (LogCategory)684, false, "Invalid setting {0}", text);
				continue;
			}
			string text2 = array2[0].ToLowerInvariant().Trim();
			string value2 = array2[1].Trim();
			if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(value2))
			{
				Log.ShipAssertTag(946156922u, (LogCategory)684, false, "Invalid setting {0}", text);
			}
			else
			{
				AddSetting(text2, value2);
			}
		}
	}

	public void AddSettings(AppSettings other)
	{
		if (other == null)
		{
			return;
		}
		foreach (string key in other._settings.Keys)
		{
			_settings[key] = other._settings[key];
		}
	}
}
