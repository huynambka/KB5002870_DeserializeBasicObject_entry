using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(Setting))]
[Serializable]
public class SettingCollection : KeyedCollection<string, Setting>
{
	protected override string GetKeyForItem(Setting item)
	{
		return item.Key;
	}

	public SettingCollection DeepCopy()
	{
		SettingCollection settingCollection = new SettingCollection();
		using IEnumerator<Setting> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			Setting current = enumerator.Current;
			settingCollection.Add((Setting)current.Clone());
		}
		return settingCollection;
	}

	public virtual void Validate()
	{
		using IEnumerator<Setting> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			Setting current = enumerator.Current;
			if (current != null)
			{
				current.Validate();
				continue;
			}
			string msg = string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidObject"), new object[1] { typeof(Setting).ToString() });
			throw new BpmException(msg, ErrorCode.InvalidObject);
		}
	}
}
