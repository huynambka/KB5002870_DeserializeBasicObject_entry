namespace Microsoft.Spatial;

public abstract class GeometryMultiCurve : GeometryCollection
{
	protected GeometryMultiCurve(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}
}
