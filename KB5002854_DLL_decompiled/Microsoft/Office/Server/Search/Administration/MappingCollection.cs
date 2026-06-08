using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class MappingCollection : IEnumerable<Mapping>, IEnumerable
{
	internal List<Mapping> mappings;

	internal ManagedProperty parent;

	public int Count => mappings.Count;

	public Mapping this[int i]
	{
		get
		{
			if (mappings[i].parent == null)
			{
				mappings[i].parent = this;
			}
			return mappings[i];
		}
		set
		{
			mappings[i] = value;
		}
	}

	public MappingCollection()
	{
		mappings = new List<Mapping>();
	}

	public void Add(Mapping mapping)
	{
		if (!Contains(mapping))
		{
			mappings.Add(mapping);
			mapping.parent = this;
		}
	}

	public void Clear()
	{
		mappings.Clear();
	}

	public bool Contains(Mapping mapping)
	{
		if (mapping == null)
		{
			throw new ArgumentNullException("mapping");
		}
		return mappings.Any(mapping.Equals);
	}

	public int IndexOf(Mapping mapping)
	{
		return mappings.IndexOf(mapping);
	}

	public void Insert(int i, Mapping mapping)
	{
		mappings.Insert(i, mapping);
		mapping.parent = this;
	}

	public bool Remove(Mapping mapping)
	{
		return mappings.Remove(mapping);
	}

	public void RemoveAt(int i)
	{
		mappings.RemoveAt(i);
	}

	public IEnumerator<Mapping> GetEnumerator()
	{
		return mappings.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
