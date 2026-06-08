using System.Globalization;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

public struct CrawledProperty
{
	private string _crawledPropertyLink;

	private string _crawledPropertyName;

	private string _crawledPropertyEncoded;

	private string _crawledPropertyType;

	private string _crawledPropertyMappedTo;

	private string _includedinIndex;

	private string _mutivalued;

	private string _propSet;

	private string _propertyName;

	private int _variantType;

	public string CrawledPropertyName
	{
		get
		{
			return _crawledPropertyName;
		}
		set
		{
			_crawledPropertyName = value;
		}
	}

	public string CrawledPropertyEncoded
	{
		get
		{
			return _crawledPropertyEncoded;
		}
		set
		{
			_crawledPropertyEncoded = value;
		}
	}

	public string CrawledPropertyLink
	{
		get
		{
			return _crawledPropertyLink;
		}
		set
		{
			_crawledPropertyLink = value;
		}
	}

	public string CrawledPropertyType
	{
		get
		{
			return _crawledPropertyType;
		}
		set
		{
			_crawledPropertyType = value;
		}
	}

	public string CrawledPropertyMappedTo
	{
		get
		{
			return _crawledPropertyMappedTo;
		}
		set
		{
			_crawledPropertyMappedTo = value;
		}
	}

	public string IncludedinIndex
	{
		get
		{
			return _includedinIndex;
		}
		set
		{
			_includedinIndex = value;
		}
	}

	public string MultiValued
	{
		get
		{
			return _mutivalued;
		}
		set
		{
			_mutivalued = value;
		}
	}

	public string PropSet
	{
		get
		{
			return _propSet;
		}
		set
		{
			_propSet = value;
		}
	}

	public int VariantType
	{
		get
		{
			return _variantType;
		}
		set
		{
			_variantType = value;
		}
	}

	public string PropertyName
	{
		get
		{
			return _propertyName;
		}
		set
		{
			_propertyName = value;
		}
	}

	public CrawledProperty(string appId, string categoryName, string crawledPropertyName, string propSet, string crawledPropertyType, string crawledPropertyMappedTo, string includedinIndex, string multivalued, int variantType, string crawlName)
	{
		_crawledPropertyName = crawledPropertyName;
		_crawledPropertyEncoded = string.Format(CultureInfo.InvariantCulture, "{0}&k={1}&propSet={2}&p={3}&v={4}", appId, categoryName, propSet, crawlName, variantType);
		_crawledPropertyLink = string.Format(CultureInfo.InvariantCulture, "<a href=\"EditCrawledProperty.aspx?appid={0}&k={1}&propSet={2}&p={3}&v={4}\">{5}</a>", appId, categoryName, propSet, crawlName, variantType, crawledPropertyName);
		_crawledPropertyType = crawledPropertyType;
		_crawledPropertyMappedTo = crawledPropertyMappedTo;
		_includedinIndex = includedinIndex;
		_mutivalued = multivalued;
		_propSet = propSet;
		_variantType = variantType;
		_propertyName = crawlName;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is CrawledProperty))
		{
			return false;
		}
		return Equals((CrawledProperty)obj);
	}

	public bool Equals(CrawledProperty other)
	{
		if (CrawledPropertyName != other.CrawledPropertyName)
		{
			return false;
		}
		return CrawledPropertyName == other.CrawledPropertyName;
	}

	public static bool operator ==(CrawledProperty point1, CrawledProperty point2)
	{
		return point1.Equals(point2);
	}

	public static bool operator !=(CrawledProperty point1, CrawledProperty point2)
	{
		return !point1.Equals(point2);
	}
}
