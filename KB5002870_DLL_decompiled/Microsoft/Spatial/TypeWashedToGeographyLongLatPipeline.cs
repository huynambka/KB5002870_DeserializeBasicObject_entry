namespace Microsoft.Spatial;

internal class TypeWashedToGeographyLongLatPipeline : TypeWashedPipeline
{
	private readonly GeographyPipeline output;

	public override bool IsGeography => true;

	public TypeWashedToGeographyLongLatPipeline(SpatialPipeline output)
	{
		this.output = output;
	}

	internal override void SetCoordinateSystem(int? epsgId)
	{
		CoordinateSystem coordinateSystem = CoordinateSystem.Geography(epsgId);
		output.SetCoordinateSystem(coordinateSystem);
	}

	internal override void Reset()
	{
		output.Reset();
	}

	internal override void BeginGeo(SpatialType type)
	{
		output.BeginGeography(type);
	}

	internal override void BeginFigure(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4)
	{
		output.BeginFigure(new GeographyPosition(coordinate2, coordinate1, coordinate3, coordinate4));
	}

	internal override void LineTo(double coordinate1, double coordinate2, double? coordinate3, double? coordinate4)
	{
		output.LineTo(new GeographyPosition(coordinate2, coordinate1, coordinate3, coordinate4));
	}

	internal override void EndFigure()
	{
		output.EndFigure();
	}

	internal override void EndGeo()
	{
		output.EndGeography();
	}
}
