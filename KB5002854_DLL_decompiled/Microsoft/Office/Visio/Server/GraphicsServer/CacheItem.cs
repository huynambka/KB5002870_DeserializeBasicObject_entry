namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal abstract class CacheItem
{
	private int cacheAge;

	public int CacheAge
	{
		get
		{
			return cacheAge;
		}
		set
		{
			cacheAge = value;
		}
	}
}
