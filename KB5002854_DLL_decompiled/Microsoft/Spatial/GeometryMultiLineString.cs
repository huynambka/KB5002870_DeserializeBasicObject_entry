using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Microsoft.Spatial;

public abstract class GeometryMultiLineString : GeometryMultiCurve
{
	public abstract ReadOnlyCollection<GeometryLineString> LineStrings { get; }

	protected GeometryMultiLineString(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", Justification = "null is a valid value")]
	public bool Equals(GeometryMultiLineString other)
	{
		return BaseEquals(other) ?? LineStrings.SequenceEqual(other.LineStrings);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as GeometryMultiLineString);
	}

	public override int GetHashCode()
	{
		return Geography.ComputeHashCodeFor(base.CoordinateSystem, LineStrings);
	}
}
