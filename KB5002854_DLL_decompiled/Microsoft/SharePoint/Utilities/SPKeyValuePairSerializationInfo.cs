using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPKeyValuePairSerializationInfo : IEnumerable<KeyValuePair<string, object>>, IEnumerable
{
	private Dictionary<string, object> m_Properties;

	public int Count
	{
		get
		{
			if (m_Properties == null)
			{
				return 0;
			}
			return m_Properties.Count;
		}
	}

	internal SPKeyValuePairSerializationInfo()
	{
		m_Properties = new Dictionary<string, object>();
	}

	public void AddValue(string name, object value)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		m_Properties.Add(name, value);
	}

	public bool TryGetValue<T>(string name, out T value)
	{
		return TryGetValue(name, out value, default(T));
	}

	public bool TryGetValue<T>(string name, out T value, T defaultValue)
	{
		if (!m_Properties.TryGetValue(name, out var value2))
		{
			value = defaultValue;
			return false;
		}
		Type typeFromHandle = typeof(T);
		string text = value2 as string;
		if (typeFromHandle.IsEnum && text != null)
		{
			value = (T)Enum.Parse(typeFromHandle, text);
		}
		else
		{
			value = (T)value2;
		}
		return true;
	}

	public object GetRawValue(string name)
	{
		object value = null;
		m_Properties.TryGetValue(name, out value);
		return value;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
	{
		return m_Properties.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_Properties.GetEnumerator();
	}
}
