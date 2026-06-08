using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

[SuppressMessage("Microsoft.Design", "CA1028", Justification = "byte required for packing")]
public enum SpatialType : byte
{
	Unknown = 0,
	Point = 1,
	LineString = 2,
	Polygon = 3,
	MultiPoint = 4,
	MultiLineString = 5,
	MultiPolygon = 6,
	Collection = 7,
	FullGlobe = 11
}
