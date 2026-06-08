using System;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.Administration;

[Serializable]
internal class ResultSort
{
	public string p;

	public SortDirection d;

	public ResultSort()
	{
	}

	public ResultSort(string propertyName, SortDirection direction)
	{
		p = propertyName;
		d = direction;
	}

	public override int GetHashCode()
	{
		int num = d.GetHashCode();
		if (p != null)
		{
			num ^= p.GetHashCode();
		}
		return num;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is ResultSort resultSort))
		{
			return false;
		}
		if (string.Equals(p, resultSort.p, StringComparison.Ordinal))
		{
			return d == resultSort.d;
		}
		return false;
	}
}
