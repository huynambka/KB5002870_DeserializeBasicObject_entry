using System.Collections.Generic;

namespace Microsoft.Spatial;

internal class GeoJsonObjectFormatterImplementation : GeoJsonObjectFormatter
{
	private readonly SpatialImplementation creator;

	private SpatialBuilder builder;

	private SpatialPipeline parsePipeline;

	public GeoJsonObjectFormatterImplementation(SpatialImplementation creator)
	{
		this.creator = creator;
	}

	public override T Read<T>(IDictionary<string, object> source)
	{
		EnsureParsePipeline();
		if (PlatformHelper.IsAssignableFrom(typeof(Geometry), typeof(T)))
		{
			new GeoJsonObjectReader(builder).ReadGeometry(source);
			return builder.ConstructedGeometry as T;
		}
		new GeoJsonObjectReader(builder).ReadGeography(source);
		return builder.ConstructedGeography as T;
	}

	public override IDictionary<string, object> Write(ISpatial value)
	{
		GeoJsonObjectWriter geoJsonObjectWriter = new GeoJsonObjectWriter();
		value.SendTo(new ForwardingSegment(geoJsonObjectWriter));
		return geoJsonObjectWriter.JsonObject;
	}

	public override SpatialPipeline CreateWriter(IGeoJsonWriter writer)
	{
		return new ForwardingSegment(new WrappedGeoJsonWriter(writer));
	}

	private void EnsureParsePipeline()
	{
		if (parsePipeline == null)
		{
			builder = creator.CreateBuilder();
			parsePipeline = creator.CreateValidator().ChainTo(builder);
		}
		else
		{
			parsePipeline.GeographyPipeline.Reset();
			parsePipeline.GeometryPipeline.Reset();
		}
	}
}
