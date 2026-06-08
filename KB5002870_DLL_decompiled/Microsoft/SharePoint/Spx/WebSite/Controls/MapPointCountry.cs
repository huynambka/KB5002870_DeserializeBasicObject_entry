using System;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

public class MapPointCountry : IComparable
{
	private string code;

	private string name;

	private string dataSource;

	public string Code => code;

	public string Name => name;

	public string DataSource => dataSource;

	public MapPointCountry(string code, string name, string dataSource)
	{
		this.code = code;
		this.name = name;
		this.dataSource = dataSource;
	}

	public static bool operator ==(MapPointCountry a, MapPointCountry b)
	{
		if (object.ReferenceEquals(null, a))
		{
			return object.ReferenceEquals(null, b);
		}
		return a.CompareTo(b) == 0;
	}

	public static bool operator <=(MapPointCountry a, MapPointCountry b)
	{
		if (object.ReferenceEquals(null, a))
		{
			return true;
		}
		return a.CompareTo(b) <= 0;
	}

	public static bool operator >=(MapPointCountry a, MapPointCountry b)
	{
		if (object.ReferenceEquals(null, a))
		{
			return object.ReferenceEquals(null, b);
		}
		return a.CompareTo(b) >= 0;
	}

	public static bool operator !=(MapPointCountry a, MapPointCountry b)
	{
		return !(a == b);
	}

	public static bool operator <(MapPointCountry a, MapPointCountry b)
	{
		return !(a >= b);
	}

	public static bool operator >(MapPointCountry a, MapPointCountry b)
	{
		return !(a <= b);
	}

	public override bool Equals(object o)
	{
		MapPointCountry mapPointCountry = o as MapPointCountry;
		if (null == mapPointCountry)
		{
			return false;
		}
		return CompareTo(mapPointCountry) == 0;
	}

	public int CompareTo(MapPointCountry country)
	{
		if (object.ReferenceEquals(null, country))
		{
			return 1;
		}
		return name.CompareTo(country.name);
	}

	int IComparable.CompareTo(object o)
	{
		MapPointCountry mapPointCountry = o as MapPointCountry;
		if (mapPointCountry == null)
		{
			throw new ArgumentException("Object is not comparable.");
		}
		return CompareTo(mapPointCountry);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
