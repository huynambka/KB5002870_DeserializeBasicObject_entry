namespace Microsoft.PerformancePoint.Scorecards;

public sealed class ClientGlobal
{
	private static IGlobalCache globalCache = new RemoteGlobalCache();

	public static IGlobalCache Cache
	{
		get
		{
			return globalCache;
		}
		set
		{
			globalCache = value;
		}
	}

	public static void SetCache(IGlobalCache cache)
	{
		globalCache = cache;
	}

	private ClientGlobal()
	{
	}
}
