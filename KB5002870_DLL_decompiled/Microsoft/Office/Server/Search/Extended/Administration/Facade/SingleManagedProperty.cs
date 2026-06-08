using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

public struct SingleManagedProperty
{
	private List<string> _toCPList;

	public string Name { get; set; }

	public string Description { get; set; }

	public int PropertyType { get; set; }

	public bool IncludeValues { get; set; }

	public List<string> ToCPList => _toCPList;

	public bool Sortable { get; set; }

	public bool Queryable { get; set; }

	public bool RefinementEnabled { get; set; }

	public bool RefinementDeep { get; set; }

	public bool StemmingEnabled { get; set; }

	public int FullTextIndexMapping { get; set; }

	public int ResultType { get; set; }

	public bool MappingDisallowed { get; set; }

	public SingleManagedProperty(string name)
	{
		this = default(SingleManagedProperty);
		Name = name;
	}

	public void AttachCPList(List<string> listCrawledProperties)
	{
		_toCPList = listCrawledProperties;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is SingleManagedProperty))
		{
			return false;
		}
		return Equals((SingleManagedProperty)obj);
	}

	public bool Equals(SingleManagedProperty other)
	{
		if (Name != other.Name)
		{
			return false;
		}
		return Name == other.Name;
	}

	public static bool operator ==(SingleManagedProperty point1, SingleManagedProperty point2)
	{
		return point1.Equals(point2);
	}

	public static bool operator !=(SingleManagedProperty point1, SingleManagedProperty point2)
	{
		return !point1.Equals(point2);
	}
}
