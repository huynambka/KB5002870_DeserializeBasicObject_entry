using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Microsoft.Spatial;

public abstract class GeographyLineString : GeographyCurve
{
	public abstract ReadOnlyCollection<GeographyPoint> Points { get; }

	protected GeographyLineString(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", Justification = "null is a valid value")]
	public bool Equals(GeographyLineString other)
	{
		return BaseEquals(other) ?? Points.SequenceEqual(other.Points);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as GeographyLineString);
	}

	public override int GetHashCode()
	{
		return Geography.ComputeHashCodeFor(base.CoordinateSystem, Points);
	}
}
