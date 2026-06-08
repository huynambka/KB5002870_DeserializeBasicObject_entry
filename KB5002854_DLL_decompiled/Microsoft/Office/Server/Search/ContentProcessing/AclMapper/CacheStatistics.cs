namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

internal struct CacheStatistics
{
	internal int Hits;

	internal int Misses;

	internal int Loads;

	internal long TotalLoadTime;

	internal long AvgLoadTime
	{
		get
		{
			if (Loads != 0)
			{
				return TotalLoadTime / Loads;
			}
			return 0L;
		}
	}

	public override string ToString()
	{
		return $"H={Hits} M={Misses} AL={AvgLoadTime}";
	}
}
