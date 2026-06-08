using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Microsoft.Spatial;

public abstract class GeographyPolygon : GeographySurface
{
	public abstract ReadOnlyCollection<GeographyLineString> Rings { get; }

	protected GeographyPolygon(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", Justification = "null is a valid value")]
	public bool Equals(GeographyPolygon other)
	{
		return BaseEquals(other) ?? Rings.SequenceEqual(other.Rings);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as GeographyPolygon);
	}

	public override int GetHashCode()
	{
		return Geography.ComputeHashCodeFor(base.CoordinateSystem, Rings);
	}
}
