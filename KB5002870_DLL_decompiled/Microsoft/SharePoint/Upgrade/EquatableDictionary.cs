using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.SharePoint.Upgrade;

internal class EquatableDictionary<K, V> : Dictionary<K, V>
{
	private object m_owner;

	private SPLog m_log;

	private string m_path;

	internal SPLog Log => m_log;

	internal string Path => m_path;

	internal object Owner => m_owner;

	internal Schema Schema => m_owner as Schema;

	public EquatableDictionary(Schema sch)
	{
		m_owner = sch;
		m_log = sch.Log;
		m_path = sch.FullName;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!obj.GetType().Equals(GetType()))
		{
			throw new ArgumentException();
		}
		bool result = true;
		EquatableDictionary<K, V> equatableDictionary = obj as EquatableDictionary<K, V>;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<K, V> current = enumerator.Current;
				if (!equatableDictionary.ContainsKey(current.Key) && Schema.Set != Schema.SetType.Super)
				{
					result = false;
					Log.Fail("{2}.[{1}] MISSING {0}", typeof(V).Name, current.Key, equatableDictionary.Path);
				}
			}
		}
		foreach (KeyValuePair<K, V> item in equatableDictionary)
		{
			if (!ContainsKey(item.Key) && Schema.Set != Schema.SetType.Sub)
			{
				result = false;
				Log.Fail("{2}.[{1}] EXTRA {0}", typeof(V).Name, item.Key, equatableDictionary.Path);
			}
		}
		using Enumerator enumerator3 = GetEnumerator();
		while (enumerator3.MoveNext())
		{
			KeyValuePair<K, V> current3 = enumerator3.Current;
			if (!equatableDictionary.ContainsKey(current3.Key))
			{
				continue;
			}
			object obj2 = current3.Value;
			object obj3 = equatableDictionary[current3.Key];
			if (typeof(V) == typeof(PropertyInfo))
			{
				if (obj2 != null)
				{
					obj2 = (obj2 as PropertyInfo).GetValue(Owner, null);
				}
				if (obj3 != null)
				{
					obj3 = (obj3 as PropertyInfo).GetValue(equatableDictionary.Owner, null);
				}
			}
			if (obj2 == null && obj3 == null)
			{
				continue;
			}
			if (obj2 == null)
			{
				result = false;
				if (typeof(V) == typeof(PropertyInfo))
				{
					Log.Fail("{1} NON NULL Property {0}", current3.Key, equatableDictionary.Path);
				}
				else
				{
					Log.Fail("{2}.[{1}] NON NULL {0}", typeof(V).Name, current3.Key, equatableDictionary.Path);
				}
				continue;
			}
			if (obj3 == null)
			{
				result = false;
				if (typeof(V) == typeof(PropertyInfo))
				{
					Log.Fail("{1} NULL Property {0}", current3.Key, equatableDictionary.Path);
				}
				else
				{
					Log.Fail("{2}.[{1}] NULL {0}", typeof(V).Name, current3.Key, equatableDictionary.Path);
				}
				continue;
			}
			if (!obj2.GetType().Equals(obj3.GetType()))
			{
				throw new ArgumentException();
			}
			if (obj2 is string && obj3 is string && typeof(V) == typeof(PropertyInfo) && current3.Key as string == "ColumnDefault")
			{
				obj2 = (obj2 as string).Replace("(", string.Empty);
				obj2 = (obj2 as string).Replace(")", string.Empty);
				obj2 = (obj2 as string).Replace(" ", string.Empty);
				obj3 = (obj3 as string).Replace("(", string.Empty);
				obj3 = (obj3 as string).Replace(")", string.Empty);
				obj3 = (obj3 as string).Replace(" ", string.Empty);
			}
			if (!obj2.Equals(obj3))
			{
				result = false;
				if (typeof(V) == typeof(PropertyInfo))
				{
					Log.Fail("{1} NON EQUAL Property {0}", current3.Key, equatableDictionary.Path);
				}
				else
				{
					Log.Fail("{2}.[{1}] NON EQUAL {0}", typeof(V).Name, current3.Key, equatableDictionary.Path);
				}
			}
		}
		return result;
	}

	public override int GetHashCode()
	{
		throw new NotImplementedException();
	}
}
