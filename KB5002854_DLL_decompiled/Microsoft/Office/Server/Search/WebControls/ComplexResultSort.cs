using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Server.Search.WebControls;

[Serializable]
public class ComplexResultSort
{
	public string name;

	public List<ResultSort> sorts;

	public ComplexResultSort()
	{
	}

	public ComplexResultSort(string name, List<ResultSort> sorts)
	{
		this.name = name;
		this.sorts = sorts;
	}

	public override int GetHashCode()
	{
		int num = 0;
		if (sorts != null)
		{
			foreach (ResultSort sort in sorts)
			{
				if (sort != null)
				{
					num ^= sort.GetHashCode();
				}
			}
		}
		if (name != null)
		{
			num ^= name.GetHashCode();
		}
		return num;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is ComplexResultSort complexResultSort))
		{
			return false;
		}
		if (sorts == null && complexResultSort.sorts == null)
		{
			return true;
		}
		if (sorts == null || complexResultSort.sorts == null)
		{
			return false;
		}
		if (string.Equals(name, complexResultSort.name, StringComparison.Ordinal))
		{
			return sorts.SequenceEqual(complexResultSort.sorts);
		}
		return false;
	}
}
