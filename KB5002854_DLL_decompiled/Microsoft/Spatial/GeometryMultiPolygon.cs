using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Microsoft.Spatial;

public abstract class GeometryMultiPolygon : GeometryMultiSurface
{
	public abstract ReadOnlyCollection<GeometryPolygon> Polygons { get; }

	protected GeometryMultiPolygon(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", Justification = "null is a valid value")]
	public bool Equals(GeometryMultiPolygon other)
	{
		return BaseEquals(other) ?? Polygons.SequenceEqual(other.Polygons);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as GeometryMultiPolygon);
	}

	public override int GetHashCode()
	{
		return Geography.ComputeHashCodeFor(base.CoordinateSystem, Polygons);
	}
}
