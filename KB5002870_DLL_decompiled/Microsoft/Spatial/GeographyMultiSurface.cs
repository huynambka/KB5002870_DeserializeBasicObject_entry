namespace Microsoft.Spatial;

public abstract class GeographyMultiSurface : GeographyCollection
{
	protected GeographyMultiSurface(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}
}
