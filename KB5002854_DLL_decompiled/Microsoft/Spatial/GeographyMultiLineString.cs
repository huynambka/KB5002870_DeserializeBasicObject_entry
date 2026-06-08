using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Microsoft.Spatial;

public abstract class GeographyMultiLineString : GeographyMultiCurve
{
	public abstract ReadOnlyCollection<GeographyLineString> LineStrings { get; }

	protected GeographyMultiLineString(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", Justification = "null is a valid value")]
	public bool Equals(GeographyMultiLineString other)
	{
		return BaseEquals(other) ?? LineStrings.SequenceEqual(other.LineStrings);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as GeographyMultiLineString);
	}

	public override int GetHashCode()
	{
		return Geography.ComputeHashCodeFor(base.CoordinateSystem, LineStrings);
	}
}
