using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Microsoft.Spatial;

public class GeographyPosition : IEquatable<GeographyPosition>
{
	private readonly double latitude;

	private readonly double longitude;

	private readonly double? m;

	private readonly double? z;

	public double Latitude => latitude;

	public double Longitude => longitude;

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "x, y, z, m make sense in context")]
	public double? M => m;

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "x, y, z, m make sense in context")]
	public double? Z => z;

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "x, y, z, m make sense in context")]
	public GeographyPosition(double latitude, double longitude, double? z, double? m)
	{
		this.latitude = latitude;
		this.longitude = longitude;
		this.z = z;
		this.m = m;
	}

	public GeographyPosition(double latitude, double longitude)
		: this(latitude, longitude, null, null)
	{
	}

	public static bool operator ==(GeographyPosition left, GeographyPosition right)
	{
		if (object.ReferenceEquals(left, null))
		{
			return object.ReferenceEquals(right, null);
		}
		if (object.ReferenceEquals(right, null))
		{
			return false;
		}
		return left.Equals(right);
	}

	public static bool operator !=(GeographyPosition left, GeographyPosition right)
	{
		return !(left == right);
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if ((object)obj.GetType() != typeof(GeographyPosition))
		{
			return false;
		}
		return Equals((GeographyPosition)obj);
	}

	public bool Equals(GeographyPosition other)
	{
		if (other != null && other.latitude.Equals(latitude) && other.longitude.Equals(longitude) && other.z.Equals(z))
		{
			return other.m.Equals(m);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int hashCode = latitude.GetHashCode();
		hashCode = (hashCode * 397) ^ longitude.GetHashCode();
		hashCode = (hashCode * 397) ^ (z.HasValue ? z.Value.GetHashCode() : 0);
		return (hashCode * 397) ^ (m.HasValue ? m.Value.GetHashCode() : 0);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "GeographyPosition(latitude:{0}, longitude:{1}, z:{2}, m:{3})", latitude, longitude, z.HasValue ? z.ToString() : "null", m.HasValue ? m.ToString() : "null");
	}
}
