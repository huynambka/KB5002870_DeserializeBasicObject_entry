namespace Microsoft.Spatial;

public abstract class GeographyPipeline
{
	public abstract void BeginGeography(SpatialType type);

	public abstract void BeginFigure(GeographyPosition position);

	public abstract void LineTo(GeographyPosition position);

	public abstract void EndFigure();

	public abstract void EndGeography();

	public abstract void SetCoordinateSystem(CoordinateSystem coordinateSystem);

	public abstract void Reset();
}
