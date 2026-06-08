namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

public struct CrawledCategory
{
	private string _categoryName;

	private string _categoryNameEncoded;

	private int _PropertiesCount;

	public string CategoryName
	{
		get
		{
			return _categoryName;
		}
		set
		{
			_categoryName = value;
		}
	}

	public string CategoryNameEncoded
	{
		get
		{
			return _categoryNameEncoded;
		}
		set
		{
			_categoryNameEncoded = value;
		}
	}

	public int PropertiesCount
	{
		get
		{
			return _PropertiesCount;
		}
		set
		{
			_PropertiesCount = value;
		}
	}

	public CrawledCategory(string categoryName, int propertiesCount, string appID)
	{
		_categoryName = categoryName;
		_categoryNameEncoded = appID + "&k=" + categoryName;
		_PropertiesCount = propertiesCount;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is CrawledCategory))
		{
			return false;
		}
		return Equals((CrawledCategory)obj);
	}

	public bool Equals(CrawledCategory other)
	{
		if (CategoryName != other.CategoryName)
		{
			return false;
		}
		return CategoryName == other.CategoryName;
	}

	public static bool operator ==(CrawledCategory point1, CrawledCategory point2)
	{
		return point1.Equals(point2);
	}

	public static bool operator !=(CrawledCategory point1, CrawledCategory point2)
	{
		return !point1.Equals(point2);
	}
}
