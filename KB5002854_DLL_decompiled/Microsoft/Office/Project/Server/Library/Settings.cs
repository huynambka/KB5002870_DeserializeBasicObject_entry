using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Library;

internal abstract class Settings<T> : IEnumerable<KeyValuePair<string, int>>, IEnumerable, IEquatable<Settings<T>> where T : SettingDefinition
{
	protected Dictionary<string, int> _settingValues = new Dictionary<string, int>();

	public int this[string settingKey]
	{
		get
		{
			return _settingValues[settingKey];
		}
		protected set
		{
			T defaultSetting = SettingDefinition.GetDefaultSetting<T>(settingKey);
			if (defaultSetting != null)
			{
				SetProperty(settingKey, value, defaultSetting);
				return;
			}
			ULS.SendTraceTag(2883649u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "setting {0} ignored since it is not defined", settingKey);
		}
	}

	protected Settings(IEnumerable<KeyValuePair<string, int>> settingValues)
	{
		IReadOnlyDictionary<string, T> allDefaultSettings = SettingDefinition.GetAllDefaultSettings<T>();
		foreach (KeyValuePair<string, T> item in allDefaultSettings)
		{
			Dictionary<string, int> settingValues2 = _settingValues;
			string key = item.Key;
			T value = item.Value;
			settingValues2[key] = value.DefaultValue;
		}
		foreach (KeyValuePair<string, int> settingValue in settingValues)
		{
			this[settingValue.Key] = settingValue.Value;
		}
	}

	protected abstract void SanityChecks();

	private void SetProperty(string key, int value, T settingDefinition)
	{
		if (!settingDefinition.IsConst)
		{
			StoreIntValue(key, value, settingDefinition);
		}
	}

	private void StoreIntValue(string key, int value, T settingDefinition)
	{
		if (settingDefinition.ConstrainIntValue(value, out var outputValue))
		{
			ULS.SendTraceTag(2883650u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Constratining the value for {0} to {1}, User entered value of {2} was out of the range of setting {3}, min = {4}, max = {5}", key, outputValue, value, key, settingDefinition.MinValue, settingDefinition.MaxValue);
		}
		_settingValues[key] = outputValue;
	}

	public IEnumerator<KeyValuePair<string, int>> GetEnumerator()
	{
		return _settingValues.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public bool Equals(Settings<T> other)
	{
		IReadOnlyDictionary<string, int> settingValues = _settingValues;
		IReadOnlyDictionary<string, int> obj = other.ToDictionary((KeyValuePair<string, int> kvp) => kvp.Key, (KeyValuePair<string, int> kvp) => kvp.Value);
		return settingValues.Equals(obj);
	}

	public override bool Equals(object other)
	{
		if (!(other is Settings<T> obj))
		{
			return false;
		}
		IReadOnlyDictionary<string, int> settingValues = _settingValues;
		return settingValues.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
