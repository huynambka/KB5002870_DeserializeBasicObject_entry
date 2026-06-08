namespace Microsoft.Spatial;

public abstract class GeometryMultiSurface : GeometryCollection
{
	internal GeometryMultiSurface(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}
}
