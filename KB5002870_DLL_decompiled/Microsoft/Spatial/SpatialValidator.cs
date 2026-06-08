namespace Microsoft.Spatial;

public static class SpatialValidator
{
	public static SpatialPipeline Create()
	{
		return SpatialImplementation.CurrentImplementation.CreateValidator();
	}
}
