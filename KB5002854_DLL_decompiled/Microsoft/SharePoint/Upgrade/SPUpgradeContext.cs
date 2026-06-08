using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUpgradeContext : SPAutoSerializingObject
{
	[Persisted]
	private Dictionary<string, string> m_dictString;

	private Dictionary<Type, object> m_dictType;

	internal Dictionary<string, string> StringDictionary
	{
		get
		{
			if (m_dictString == null)
			{
				m_dictString = new Dictionary<string, string>();
			}
			return m_dictString;
		}
	}

	internal Dictionary<Type, object> TypeDictionary
	{
		get
		{
			if (m_dictType == null)
			{
				m_dictType = new Dictionary<Type, object>();
			}
			return m_dictType;
		}
	}

	public string this[string key]
	{
		get
		{
			if (StringDictionary.TryGetValue(key, out var value))
			{
				return value;
			}
			return null;
		}
		set
		{
			StringDictionary[key] = value;
		}
	}

	public object this[Type key]
	{
		get
		{
			if (TypeDictionary.TryGetValue(key, out var value))
			{
				return value;
			}
			return null;
		}
		set
		{
			TypeDictionary[key] = value;
		}
	}

	public void Clear()
	{
		StringDictionary.Clear();
		TypeDictionary.Clear();
	}

	internal void EnsureAttribute(string name, Type type, object defaultValue)
	{
		object obj;
		if ((obj = this[name]) == null)
		{
			obj = defaultValue;
			this[name] = obj as string;
		}
		if (!obj.GetType().Equals(type))
		{
			throw new InvalidCastException();
		}
	}
}
