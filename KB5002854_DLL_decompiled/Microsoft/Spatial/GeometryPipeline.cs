namespace Microsoft.Spatial;

public abstract class GeometryPipeline
{
	public abstract void BeginGeometry(SpatialType type);

	public abstract void BeginFigure(GeometryPosition position);

	public abstract void LineTo(GeometryPosition position);

	public abstract void EndFigure();

	public abstract void EndGeometry();

	public abstract void SetCoordinateSystem(CoordinateSystem coordinateSystem);

	public abstract void Reset();
}
