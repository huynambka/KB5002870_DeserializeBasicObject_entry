using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Access.Server.Query;

internal class QueryValueComparer : IEqualityComparer<object>
{
	private StringComparer m_comparer;

	public QueryValueComparer(CultureInfo cultureInfo)
	{
		m_comparer = StringComparer.Create(cultureInfo, ignoreCase: true);
	}

	bool IEqualityComparer<object>.Equals(object x, object y)
	{
		if (x is string && y is string)
		{
			return m_comparer.Equals(x, y);
		}
		return EqualityComparer<object>.Default.Equals(x, y);
	}

	int IEqualityComparer<object>.GetHashCode(object obj)
	{
		if (obj is string)
		{
			return m_comparer.GetHashCode(obj);
		}
		return EqualityComparer<object>.Default.GetHashCode();
	}
}
