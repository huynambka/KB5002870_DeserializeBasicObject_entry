using System;
using System.Collections.Concurrent;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPFallbackCollection<T> : SPBaseCollection
{
	private ConcurrentDictionary<int, T> m_fallbackList;

	private bool m_isDirty;

	internal override bool IsDirty => m_isDirty;

	public override int Count => m_fallbackList.Count;

	public SPFallbackCollection()
	{
		m_fallbackList = new ConcurrentDictionary<int, T>();
	}

	public bool TryGetFallbackIdentifier(T from, out T to)
	{
		object obj = from;
		if (m_fallbackList.TryGetValue(obj.GetHashCode(), out to))
		{
			return true;
		}
		to = default(T);
		return false;
	}

	public void AddFallback(T from, T to)
	{
		if (from == null)
		{
			throw new ArgumentNullException("from");
		}
		if (to == null)
		{
			throw new ArgumentNullException("to");
		}
		m_fallbackList[from.GetHashCode()] = to;
		m_isDirty = true;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		throw new NotImplementedException();
	}

	internal override void Undirty()
	{
		m_isDirty = false;
	}
}
