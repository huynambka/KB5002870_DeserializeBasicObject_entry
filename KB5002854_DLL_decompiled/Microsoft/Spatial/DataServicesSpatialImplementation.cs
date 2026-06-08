namespace Microsoft.Spatial;

internal class DataServicesSpatialImplementation : SpatialImplementation
{
	public override SpatialOperations Operations { get; set; }

	public override SpatialBuilder CreateBuilder()
	{
		GeographyBuilderImplementation geographyBuilderImplementation = new GeographyBuilderImplementation(this);
		GeometryBuilderImplementation geometryBuilderImplementation = new GeometryBuilderImplementation(this);
		ForwardingSegment forwardingSegment = new ForwardingSegment(geographyBuilderImplementation, geometryBuilderImplementation);
		return new SpatialBuilder(forwardingSegment, forwardingSegment, geographyBuilderImplementation, geometryBuilderImplementation);
	}

	public override GmlFormatter CreateGmlFormatter()
	{
		return new GmlFormatterImplementation(this);
	}

	public override GeoJsonObjectFormatter CreateGeoJsonObjectFormatter()
	{
		return new GeoJsonObjectFormatterImplementation(this);
	}

	public override WellKnownTextSqlFormatter CreateWellKnownTextSqlFormatter()
	{
		return new WellKnownTextSqlFormatterImplementation(this);
	}

	public override WellKnownTextSqlFormatter CreateWellKnownTextSqlFormatter(bool allowOnlyTwoDimensions)
	{
		return new WellKnownTextSqlFormatterImplementation(this, allowOnlyTwoDimensions);
	}

	public override SpatialPipeline CreateValidator()
	{
		return new ForwardingSegment(new SpatialValidatorImplementation());
	}
}
