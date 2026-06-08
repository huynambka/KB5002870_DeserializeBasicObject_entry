using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Spatial;

public abstract class SpatialFormatter<TReaderStream, TWriterStream>
{
	private readonly SpatialImplementation creator;

	protected SpatialFormatter(SpatialImplementation creator)
	{
		Util.CheckArgumentNull(creator, "creator");
		this.creator = creator;
	}

	public TResult Read<TResult>(TReaderStream input) where TResult : class, ISpatial
	{
		KeyValuePair<SpatialPipeline, IShapeProvider> keyValuePair = MakeValidatingBuilder();
		IShapeProvider value = keyValuePair.Value;
		Read<TResult>(input, keyValuePair.Key);
		if (PlatformHelper.IsAssignableFrom(typeof(Geometry), typeof(TResult)))
		{
			return (TResult)(object)value.ConstructedGeometry;
		}
		return (TResult)(object)value.ConstructedGeography;
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "The type hierarchy is too deep to have a specificly typed Read for each of them.")]
	public void Read<TResult>(TReaderStream input, SpatialPipeline pipeline) where TResult : class, ISpatial
	{
		if (PlatformHelper.IsAssignableFrom(typeof(Geometry), typeof(TResult)))
		{
			ReadGeometry(input, pipeline);
		}
		else
		{
			ReadGeography(input, pipeline);
		}
	}

	public void Write(ISpatial spatial, TWriterStream writerStream)
	{
		SpatialPipeline destination = CreateWriter(writerStream);
		spatial.SendTo(destination);
	}

	public abstract SpatialPipeline CreateWriter(TWriterStream writerStream);

	protected abstract void ReadGeography(TReaderStream readerStream, SpatialPipeline pipeline);

	protected abstract void ReadGeometry(TReaderStream readerStream, SpatialPipeline pipeline);

	protected KeyValuePair<SpatialPipeline, IShapeProvider> MakeValidatingBuilder()
	{
		SpatialBuilder spatialBuilder = creator.CreateBuilder();
		SpatialPipeline spatialPipeline = creator.CreateValidator();
		spatialPipeline.ChainTo(spatialBuilder);
		return new KeyValuePair<SpatialPipeline, IShapeProvider>(spatialPipeline, spatialBuilder);
	}
}
