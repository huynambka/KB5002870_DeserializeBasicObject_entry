using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

public abstract class GeographyFullGlobe : GeographySurface
{
	protected GeographyFullGlobe(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1011", Justification = "Method should not be declared on base")]
	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", Justification = "null is a valid value")]
	public bool Equals(GeographyFullGlobe other)
	{
		return BaseEquals(other) ?? true;
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as GeographyFullGlobe);
	}

	public override int GetHashCode()
	{
		CoordinateSystem coords = base.CoordinateSystem;
		int[] fields = new int[1];
		return Geography.ComputeHashCodeFor(coords, fields);
	}
}
