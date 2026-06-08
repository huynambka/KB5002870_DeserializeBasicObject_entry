namespace Microsoft.Spatial;

public abstract class GeographyCurve : Geography
{
	protected GeographyCurve(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}
}
