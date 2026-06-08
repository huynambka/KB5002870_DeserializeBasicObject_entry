using System.Collections.Generic;

namespace Microsoft.Spatial;

public abstract class GeoJsonObjectFormatter
{
	public static GeoJsonObjectFormatter Create()
	{
		return SpatialImplementation.CurrentImplementation.CreateGeoJsonObjectFormatter();
	}

	public abstract T Read<T>(IDictionary<string, object> source) where T : class, ISpatial;

	public abstract IDictionary<string, object> Write(ISpatial value);

	public abstract SpatialPipeline CreateWriter(IGeoJsonWriter writer);
}
