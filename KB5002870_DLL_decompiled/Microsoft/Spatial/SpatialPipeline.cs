using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

public class SpatialPipeline
{
	private GeographyPipeline geographyPipeline;

	private GeometryPipeline geometryPipeline;

	private SpatialPipeline startingLink;

	public virtual GeographyPipeline GeographyPipeline => geographyPipeline;

	public virtual GeometryPipeline GeometryPipeline => geometryPipeline;

	public SpatialPipeline StartingLink
	{
		get
		{
			return startingLink;
		}
		set
		{
			startingLink = value;
		}
	}

	public SpatialPipeline()
	{
		startingLink = this;
	}

	public SpatialPipeline(GeographyPipeline geographyPipeline, GeometryPipeline geometryPipeline)
	{
		this.geographyPipeline = geographyPipeline;
		this.geometryPipeline = geometryPipeline;
		startingLink = this;
	}

	[SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates", Justification = "we have DrawGeometry and DrawGeography properties that can be used instead of the implicit cast")]
	public static implicit operator GeographyPipeline(SpatialPipeline spatialPipeline)
	{
		return spatialPipeline?.GeographyPipeline;
	}

	[SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates", Justification = "we have DrawGeometry and DrawGeography properties that can be used instead of the implicit cast")]
	public static implicit operator GeometryPipeline(SpatialPipeline spatialPipeline)
	{
		return spatialPipeline?.GeometryPipeline;
	}

	public virtual SpatialPipeline ChainTo(SpatialPipeline destination)
	{
		throw new NotImplementedException();
	}
}
