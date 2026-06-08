using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Microsoft.Spatial;

public abstract class GeometryCollection : Geometry
{
	public abstract ReadOnlyCollection<Geometry> Geometries { get; }

	protected GeometryCollection(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", Justification = "null is a valid value")]
	public bool Equals(GeometryCollection other)
	{
		return BaseEquals(other) ?? Geometries.SequenceEqual(other.Geometries);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as GeometryCollection);
	}

	public override int GetHashCode()
	{
		return Geography.ComputeHashCodeFor(base.CoordinateSystem, Geometries);
	}
}
