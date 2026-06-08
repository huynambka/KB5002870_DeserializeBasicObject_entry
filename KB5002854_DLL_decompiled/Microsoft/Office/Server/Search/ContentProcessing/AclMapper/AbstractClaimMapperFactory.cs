namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public abstract class AbstractClaimMapperFactory
{
	private class StatisticsLock
	{
	}

	private readonly StatisticsLock _statisticsLock = new StatisticsLock();

	private int _claimLookups;

	public int ClaimLookups
	{
		get
		{
			lock (_statisticsLock)
			{
				return _claimLookups;
			}
		}
	}

	public void RecordClaimLookupStatistics(int claimLookups)
	{
		lock (_statisticsLock)
		{
			_claimLookups += claimLookups;
		}
	}
}
