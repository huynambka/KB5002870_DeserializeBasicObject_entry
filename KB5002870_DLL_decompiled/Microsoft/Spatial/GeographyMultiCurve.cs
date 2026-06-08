namespace Microsoft.Spatial;

public abstract class GeographyMultiCurve : GeographyCollection
{
	protected GeographyMultiCurve(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}
}
