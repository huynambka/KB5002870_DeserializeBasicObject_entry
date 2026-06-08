using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

public class SpatialBuilder : SpatialPipeline, IShapeProvider, IGeographyProvider, IGeometryProvider
{
	private readonly IGeographyProvider geographyOutput;

	private readonly IGeometryProvider geometryOutput;

	public Geography ConstructedGeography => geographyOutput.ConstructedGeography;

	public Geometry ConstructedGeometry => geometryOutput.ConstructedGeometry;

	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Not following the event-handler pattern")]
	public event Action<Geography> ProduceGeography
	{
		add
		{
			geographyOutput.ProduceGeography += value;
		}
		remove
		{
			geographyOutput.ProduceGeography -= value;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Not following the event-handler pattern")]
	public event Action<Geometry> ProduceGeometry
	{
		add
		{
			geometryOutput.ProduceGeometry += value;
		}
		remove
		{
			geometryOutput.ProduceGeometry -= value;
		}
	}

	public SpatialBuilder(GeographyPipeline geographyInput, GeometryPipeline geometryInput, IGeographyProvider geographyOutput, IGeometryProvider geometryOutput)
		: base(geographyInput, geometryInput)
	{
		this.geographyOutput = geographyOutput;
		this.geometryOutput = geometryOutput;
	}

	public static SpatialBuilder Create()
	{
		return SpatialImplementation.CurrentImplementation.CreateBuilder();
	}
}
