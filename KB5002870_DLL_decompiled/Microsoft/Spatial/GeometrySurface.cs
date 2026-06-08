namespace Microsoft.Spatial;

public abstract class GeometrySurface : Geometry
{
	internal GeometrySurface(CoordinateSystem coordinateSystem, SpatialImplementation creator)
		: base(coordinateSystem, creator)
	{
	}
}
