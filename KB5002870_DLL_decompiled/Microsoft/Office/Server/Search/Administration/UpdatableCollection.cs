using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class UpdatableCollection<Key, T> : IEnumerable<T>, IEnumerable
{
	private DateTime lastRefresh = DateTime.MinValue;

	protected TimeSpan refreshInterval = new TimeSpan(0, 0, 5);

	protected Dictionary<Key, T> values;

	public T this[Key id]
	{
		get
		{
			EnsureRefresh();
			return values[id];
		}
	}

	public int Count
	{
		get
		{
			EnsureRefresh();
			return values.Count;
		}
	}

	public bool Contains(Key id)
	{
		EnsureRefresh();
		return values.ContainsKey(id);
	}

	public void ForceRefresh()
	{
		lastRefresh = DateTime.MinValue;
	}

	protected abstract void Refresh();

	internal void EnsureRefresh()
	{
		DateTime now = DateTime.Now;
		if (now - lastRefresh >= refreshInterval)
		{
			Refresh();
			lastRefresh = now;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		EnsureRefresh();
		return values.Values.GetEnumerator();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		EnsureRefresh();
		return values.Values.GetEnumerator();
	}

	public T[] ToArray()
	{
		return new List<T>(this).ToArray();
	}
}
