namespace Microsoft.Spatial;

internal abstract class TypeWashedPipeline
{
	public abstract bool IsGeography { get; }

	internal abstract void SetCoordinateSystem(int? epsgId);

	internal abstract void Reset();

	internal abstract void BeginGeo(SpatialType type);

	internal abstract void BeginFigure(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4);

	internal abstract void LineTo(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4);

	internal abstract void EndFigure();

	internal abstract void EndGeo();
}
