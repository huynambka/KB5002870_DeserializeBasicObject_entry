namespace Microsoft.Spatial;

public abstract class GeometryCurve : Geometry
{
	protected GeometryCurve(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}
}
