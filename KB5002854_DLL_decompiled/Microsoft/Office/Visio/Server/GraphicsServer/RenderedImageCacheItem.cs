namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class RenderedImageCacheItem : CacheItem
{
	private RasterDiagram diagram;

	internal RasterDiagram Diagram
	{
		get
		{
			return diagram;
		}
		set
		{
			diagram = value;
		}
	}
}
