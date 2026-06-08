namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class RenderedCacheItem : CacheItem
{
	private VectorDiagram diagram;

	internal VectorDiagram Diagram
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
