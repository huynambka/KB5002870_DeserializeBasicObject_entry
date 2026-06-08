using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

internal abstract class SpatialReader<TSource>
{
	protected SpatialPipeline Destination { get; set; }

	protected SpatialReader(SpatialPipeline destination)
	{
		Util.CheckArgumentNull(destination, "destination");
		Destination = destination;
	}

	[SuppressMessage("DataWeb.Usage", "AC0014:DoNotHandleProhibitedExceptionsRule", Justification = "We're calling this correctly")]
	public void ReadGeography(TSource input)
	{
		Util.CheckArgumentNull(input, "input");
		try
		{
			ReadGeographyImplementation(input);
		}
		catch (Exception ex)
		{
			if (Util.IsCatchableExceptionType(ex))
			{
				throw new ParseErrorException(ex.Message, ex);
			}
			throw;
		}
	}

	[SuppressMessage("DataWeb.Usage", "AC0014:DoNotHandleProhibitedExceptionsRule", Justification = "We're calling this correctly")]
	public void ReadGeometry(TSource input)
	{
		Util.CheckArgumentNull(input, "input");
		try
		{
			ReadGeometryImplementation(input);
		}
		catch (Exception ex)
		{
			if (Util.IsCatchableExceptionType(ex))
			{
				throw new ParseErrorException(ex.Message, ex);
			}
			throw;
		}
	}

	public virtual void Reset()
	{
		((GeographyPipeline)Destination).Reset();
		((GeometryPipeline)Destination).Reset();
	}

	protected abstract void ReadGeometryImplementation(TSource input);

	protected abstract void ReadGeographyImplementation(TSource input);
}
