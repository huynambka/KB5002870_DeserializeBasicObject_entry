namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class ODCCacheItem : CacheItem
{
	private DataConnectionSettings dataConnectionSettings;

	internal DataConnectionSettings ConnectionSettings
	{
		get
		{
			return dataConnectionSettings;
		}
		set
		{
			dataConnectionSettings = value;
		}
	}
}
