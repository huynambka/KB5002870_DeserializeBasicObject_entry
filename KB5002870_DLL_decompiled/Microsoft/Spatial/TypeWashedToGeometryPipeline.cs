namespace Microsoft.Spatial;

internal class TypeWashedToGeometryPipeline : TypeWashedPipeline
{
	private readonly GeometryPipeline output;

	public override bool IsGeography => false;

	public TypeWashedToGeometryPipeline(SpatialPipeline output)
	{
		this.output = output;
	}

	internal override void SetCoordinateSystem(int? epsgId)
	{
		CoordinateSystem coordinateSystem = CoordinateSystem.Geometry(epsgId);
		output.SetCoordinateSystem(coordinateSystem);
	}

	internal override void Reset()
	{
		output.Reset();
	}

	internal override void BeginGeo(SpatialType type)
	{
		output.BeginGeometry(type);
	}

	internal override void BeginFigure(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4)
	{
		output.BeginFigure(new GeometryPosition(coordinate1, coordinate2, coordinate3, coordinate4));
	}

	internal override void LineTo(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4)
	{
		output.LineTo(new GeometryPosition(coordinate1, coordinate2, coordinate3, coordinate4));
	}

	internal override void EndFigure()
	{
		output.EndFigure();
	}

	internal override void EndGeo()
	{
		output.EndGeometry();
	}
}
