using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

public abstract class SpatialImplementation
{
	private static SpatialImplementation spatialImplementation = new DataServicesSpatialImplementation();

	public static SpatialImplementation CurrentImplementation
	{
		get
		{
			return spatialImplementation;
		}
		internal set
		{
			spatialImplementation = value;
		}
	}

	public abstract SpatialOperations Operations { get; set; }

	public abstract SpatialBuilder CreateBuilder();

	public abstract GeoJsonObjectFormatter CreateGeoJsonObjectFormatter();

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Gml", Justification = "Gml is the common name for this format")]
	public abstract GmlFormatter CreateGmlFormatter();

	public abstract WellKnownTextSqlFormatter CreateWellKnownTextSqlFormatter();

	public abstract WellKnownTextSqlFormatter CreateWellKnownTextSqlFormatter(bool allowOnlyTwoDimensions);

	public abstract SpatialPipeline CreateValidator();

	internal SpatialOperations VerifyAndGetNonNullOperations()
	{
		SpatialOperations operations = Operations;
		if (operations == null)
		{
			throw new NotImplementedException(Strings.SpatialImplementation_NoRegisteredOperations);
		}
		return operations;
	}
}
