using System;

namespace Microsoft.Office.Server.Search.WebControls;

internal class FilterCountName : IComparable<FilterCountName>
{
	private long count;

	private string name;

	internal long Count
	{
		get
		{
			return count;
		}
		set
		{
			count = value;
		}
	}

	internal string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public FilterCountName(long count, string name)
	{
		Name = name;
		Count = count;
	}

	int IComparable<FilterCountName>.CompareTo(FilterCountName other)
	{
		if (Count == other.Count)
		{
			return string.Compare(Name, other.Name, StringComparison.InvariantCultureIgnoreCase);
		}
		return -Count.CompareTo(other.Count);
	}
}
