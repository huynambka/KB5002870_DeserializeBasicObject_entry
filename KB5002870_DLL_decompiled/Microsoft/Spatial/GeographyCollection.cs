using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Microsoft.Spatial;

public abstract class GeographyCollection : Geography
{
	public abstract ReadOnlyCollection<Geography> Geographies { get; }

	protected GeographyCollection(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", Justification = "null is a valid value")]
	public bool Equals(GeographyCollection other)
	{
		return BaseEquals(other) ?? Geographies.SequenceEqual(other.Geographies);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as GeographyCollection);
	}

	public override int GetHashCode()
	{
		return Geography.ComputeHashCodeFor(base.CoordinateSystem, Geographies);
	}
}
