using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Microsoft.Spatial;

public abstract class GeographyMultiPoint : GeographyCollection
{
	public abstract ReadOnlyCollection<GeographyPoint> Points { get; }

	protected GeographyMultiPoint(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", Justification = "null is a valid value")]
	public bool Equals(GeographyMultiPoint other)
	{
		return BaseEquals(other) ?? Points.SequenceEqual(other.Points);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as GeographyMultiPoint);
	}

	public override int GetHashCode()
	{
		return Geography.ComputeHashCodeFor(base.CoordinateSystem, Points);
	}
}
