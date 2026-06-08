using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPFallback<T>
{
	public delegate bool IsMatched(T supported, T desired);

	private static object s_syncRoot = new object();

	private SPFallbackCollection<T> m_fallbackCollection;

	private ConcurrentDictionary<int, ArrayList> m_paths;

	public SPFallback(SPFallbackCollection<T> fallbackCollection)
	{
		if (fallbackCollection == null)
		{
			throw new ArgumentNullException("fallbackCollection");
		}
		m_fallbackCollection = fallbackCollection;
		m_paths = new ConcurrentDictionary<int, ArrayList>();
	}

	public ArrayList GetPath(T node)
	{
		ArrayList value = null;
		if (m_fallbackCollection.IsDirty)
		{
			lock (s_syncRoot)
			{
				if (m_fallbackCollection.IsDirty)
				{
					m_paths.Clear();
					m_fallbackCollection.Undirty();
				}
			}
		}
		if (!m_paths.TryGetValue(node.GetHashCode(), out value))
		{
			value = new ArrayList();
			value.Add(node);
			T to = node;
			while (m_fallbackCollection.TryGetFallbackIdentifier(to, out to))
			{
				if (m_paths.ContainsKey(to.GetHashCode()))
				{
					value.InsertRange(0, m_paths[to.GetHashCode()]);
					break;
				}
				value.Insert(0, to);
			}
			m_paths[node.GetHashCode()] = value;
			to = node;
			ArrayList arrayList = value;
			while (m_fallbackCollection.TryGetFallbackIdentifier(to, out to) && !m_paths.ContainsKey(to.GetHashCode()))
			{
				arrayList = new ArrayList(arrayList);
				arrayList.RemoveAt(arrayList.Count - 1);
				m_paths[to.GetHashCode()] = arrayList;
			}
		}
		return m_paths[node.GetHashCode()];
	}

	private bool GetPathLength(T startNode, T endNode, out int length)
	{
		bool result = false;
		length = 32767;
		ArrayList path = GetPath(startNode);
		ArrayList path2 = GetPath(endNode);
		int count = path.Count;
		int count2 = path2.Count;
		int i;
		for (i = 0; i < count && i < count2 && path[i].Equals(path2[i]); i++)
		{
		}
		length = count + count2 - 2 * i;
		if (i == count || i == count2)
		{
			result = true;
		}
		return result;
	}

	public bool TryDetermineBestMatch(T[] supporteds, T[] desireds, IsMatched isMatched, LanguageDecisionOptions options, out T bestMatch)
	{
		bool flag = false;
		bestMatch = default(T);
		if (desireds == null || supporteds == null)
		{
			return false;
		}
		if (desireds.GetLength(0) == 0 || supporteds.GetLength(0) == 0)
		{
			return false;
		}
		int num = 32767;
		bool flag2 = false;
		foreach (T val in desireds)
		{
			for (int j = 0; j < supporteds.Length; j++)
			{
				T val2 = supporteds[j];
				if (val2.Equals(val))
				{
					bestMatch = val2;
					return true;
				}
			}
			foreach (T val3 in supporteds)
			{
				if (isMatched != null && isMatched(val3, val))
				{
					bestMatch = val3;
					return true;
				}
				if ((options & LanguageDecisionOptions.NoFuzzyMatching) == LanguageDecisionOptions.NoFuzzyMatching)
				{
					continue;
				}
				int length;
				bool pathLength = GetPathLength(val, val3, out length);
				if (length < num)
				{
					num = length;
					bestMatch = val3;
					if (!flag)
					{
						flag = true;
					}
				}
				else if (length == num && !flag2 && pathLength)
				{
					flag2 = pathLength;
					bestMatch = val3;
					if (!flag)
					{
						flag = true;
					}
				}
			}
		}
		return flag;
	}
}
