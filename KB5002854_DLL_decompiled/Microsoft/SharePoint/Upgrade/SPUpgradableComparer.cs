using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

internal sealed class SPUpgradableComparer<T> : IComparer<T> where T : SPPersistedObject
{
	private Dictionary<Type, int> m_dict;

	public SPUpgradableComparer()
	{
	}

	public SPUpgradableComparer(Type[] sortedTypes)
	{
		m_dict = new Dictionary<Type, int>(sortedTypes.Length);
		for (int i = 0; i < sortedTypes.Length; i++)
		{
			m_dict[sortedTypes[i]] = i;
		}
	}

	public int Compare(T x, T y)
	{
		if (null == x && null == y)
		{
			return 0;
		}
		if (null == x)
		{
			return -1;
		}
		if (null == y)
		{
			return 1;
		}
		Type type = x.GetType();
		Type type2 = y.GetType();
		if (type.Equals(type2))
		{
			return x.Name.Length.CompareTo(y.Name.Length);
		}
		if (m_dict == null)
		{
			throw new InvalidOperationException();
		}
		int value;
		bool flag = m_dict.TryGetValue(type, out value);
		int value2;
		bool flag2 = m_dict.TryGetValue(type2, out value2);
		if (flag && flag2)
		{
			return value.CompareTo(value2);
		}
		if (flag)
		{
			return -1;
		}
		return 1;
	}
}
