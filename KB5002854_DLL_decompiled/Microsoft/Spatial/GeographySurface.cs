namespace Microsoft.Spatial;

public abstract class GeographySurface : Geography
{
	protected GeographySurface(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}
}
