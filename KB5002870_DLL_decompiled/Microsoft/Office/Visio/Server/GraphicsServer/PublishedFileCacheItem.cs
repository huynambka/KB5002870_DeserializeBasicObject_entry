namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class PublishedFileCacheItem : CacheItem
{
	private object publishedFile;

	internal object PublishedFile
	{
		get
		{
			return publishedFile;
		}
		set
		{
			publishedFile = value;
		}
	}
}
