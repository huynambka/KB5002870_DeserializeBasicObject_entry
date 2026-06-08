using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPResourcePathComparer : IEqualityComparer<SPResourcePath>
{
	private readonly StringComparison m_stringComparison;

	public static SPResourcePathComparer Ordinal { get; private set; }

	public static SPResourcePathComparer OrdinalIgnoreCase { get; private set; }

	static SPResourcePathComparer()
	{
		Ordinal = new SPResourcePathComparer(StringComparison.Ordinal);
		OrdinalIgnoreCase = new SPResourcePathComparer(StringComparison.OrdinalIgnoreCase);
	}

	private SPResourcePathComparer(StringComparison stringComparison)
	{
		m_stringComparison = stringComparison;
	}

	public bool Equals(SPResourcePath x, SPResourcePath y)
	{
		return SPResourcePath.Equals(x, y, m_stringComparison);
	}

	public int GetHashCode(SPResourcePath obj)
	{
		return obj.GetHashCode();
	}
}
