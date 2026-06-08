namespace Microsoft.Spatial;

public static class SpatialTypeExtensions
{
	public static void SendTo(this ISpatial shape, SpatialPipeline destination)
	{
		if (shape != null)
		{
			if (PlatformHelper.IsSubclassOf(shape.GetType(), typeof(Geometry)))
			{
				((Geometry)shape).SendTo(destination);
			}
			else
			{
				((Geography)shape).SendTo(destination);
			}
		}
	}
}
