using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDiagnosticsCollection<T> : IEnumerable<T>, IEnumerable where T : SPDiagnosticsItem
{
	private List<T> m_items;

	private Dictionary<uint, T> m_itemsById;

	private Dictionary<string, T> m_itemsByName;

	public T this[uint key]
	{
		get
		{
			if (m_itemsById == null)
			{
				Dictionary<uint, T> dictionary = new Dictionary<uint, T>();
				foreach (T item in m_items)
				{
					T current = item;
					dictionary.Add(current.Id, current);
				}
				m_itemsById = dictionary;
			}
			if (m_itemsById.ContainsKey(key))
			{
				return m_itemsById[key];
			}
			return null;
		}
	}

	public T this[string name]
	{
		get
		{
			if (m_itemsByName == null)
			{
				Dictionary<string, T> dictionary = new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase);
				foreach (T item in m_items)
				{
					T current = item;
					dictionary.Add(current.Name, current);
				}
				m_itemsByName = dictionary;
			}
			if (m_itemsByName.ContainsKey(name))
			{
				return m_itemsByName[name];
			}
			return null;
		}
	}

	public SPDiagnosticsCollection(IEnumerable<T> items)
	{
		m_items = new List<T>(items);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<T> GetEnumerator()
	{
		return m_items.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_items.GetEnumerator();
	}
}
