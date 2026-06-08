using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Microsoft.Spatial;

public class GeometryPosition : IEquatable<GeometryPosition>
{
	private readonly double? m;

	private readonly double x;

	private readonly double y;

	private readonly double? z;

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "x, y, z, m make sense in context")]
	public double? M => m;

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "x, y, z, m make sense in context")]
	public double X => x;

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "x, y, z, m make sense in context")]
	public double Y => y;

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "x, y, z, m make sense in context")]
	public double? Z => z;

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "x, y, z, m make sense in context")]
	public GeometryPosition(double x, double y, double? z, double? m)
	{
		this.x = x;
		this.y = y;
		this.z = z;
		this.m = m;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704", Justification = "x, y make sense in context")]
	public GeometryPosition(double x, double y)
		: this(x, y, null, null)
	{
	}

	public static bool operator ==(GeometryPosition left, GeometryPosition right)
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

	public static bool operator !=(GeometryPosition left, GeometryPosition right)
	{
		return !(left == right);
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if ((object)obj.GetType() != typeof(GeometryPosition))
		{
			return false;
		}
		return Equals((GeometryPosition)obj);
	}

	public bool Equals(GeometryPosition other)
	{
		if (other != null && other.x.Equals(x) && other.y.Equals(y) && other.z.Equals(z))
		{
			return other.m.Equals(m);
		}
		return false;
	}

	public override int GetHashCode()
	{
		int hashCode = x.GetHashCode();
		hashCode = (hashCode * 397) ^ y.GetHashCode();
		hashCode = (hashCode * 397) ^ (z.HasValue ? z.Value.GetHashCode() : 0);
		return (hashCode * 397) ^ (m.HasValue ? m.Value.GetHashCode() : 0);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "GeometryPosition({0}, {1}, {2}, {3})", x, y, z.HasValue ? z.ToString() : "null", m.HasValue ? m.ToString() : "null");
	}
}
