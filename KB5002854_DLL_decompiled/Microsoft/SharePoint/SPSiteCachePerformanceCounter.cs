using System.Threading;

namespace Microsoft.SharePoint;

internal class SPSiteCachePerformanceCounter
{
	private long m_TotalSiteIdLookupInMemoryCacheHit;

	private long m_TotalSiteIdLookupInMemoryCacheMiss;

	private long m_TotalSiteIdLookupFileSystemCacheHit;

	private long m_TotalSiteIdLookupFileSystemCacheMiss;

	private long m_TotalSiteIdLookupDatabaseHit;

	private long m_TotalSiteIdLookupDatabaseMiss;

	private long m_TotalWebAppIdLookupInMemoryCacheHit;

	private long m_TotalWebAppIdLookupInMemoryCacheMiss;

	private long m_TotalWebAppIdLookupFileSystemCacheHit;

	private long m_TotalWebAppIdLookupFileSystemCacheMiss;

	private long m_TotalWebAppIdLookupDatabaseHit;

	private long m_TotalWebAppIdLookupDatabaseMiss;

	private long m_TotalHNSCLookupInMemoryCacheHit;

	private long m_TotalHNSCLookupInMemoryCacheMiss;

	private long m_TotalHNSCLookupFileSystemCacheHit;

	private long m_TotalHNSCLookupFileSystemCacheMiss;

	private long m_TotalHNSCLookupDatabaseHit;

	private long m_TotalHNSCLookupDatabaseMiss;

	internal long TotalSiteIdLookupInMemoryCacheHit => m_TotalSiteIdLookupInMemoryCacheHit;

	internal long TotalSiteIdLookupInMemoryCacheMiss => m_TotalSiteIdLookupInMemoryCacheMiss;

	internal long TotalSiteIdLookupFileSystemCacheHit => m_TotalSiteIdLookupFileSystemCacheHit;

	internal long TotalSiteIdLookupFileSystemCacheMiss => m_TotalSiteIdLookupFileSystemCacheMiss;

	internal long TotalSiteIdLookupDatabaseHit => m_TotalSiteIdLookupDatabaseHit;

	internal long TotalSiteIdLookupDatabaseMiss => m_TotalSiteIdLookupDatabaseMiss;

	internal long TotalWebAppIdLookupInMemoryCacheHit => m_TotalWebAppIdLookupInMemoryCacheHit;

	internal long TotalWebAppIdLookupInMemoryCacheMiss => m_TotalWebAppIdLookupInMemoryCacheMiss;

	internal long TotalWebAppIdLookupFileSystemCacheHit => m_TotalWebAppIdLookupFileSystemCacheHit;

	internal long TotalWebAppIdLookupFileSystemCacheMiss => m_TotalWebAppIdLookupFileSystemCacheMiss;

	internal long TotalWebAppIdLookupDatabaseHit => m_TotalWebAppIdLookupDatabaseHit;

	internal long TotalWebAppIdLookupDatabaseMiss => m_TotalWebAppIdLookupDatabaseMiss;

	internal long TotalHNSCLookupInMemoryCacheHit => m_TotalHNSCLookupInMemoryCacheHit;

	internal long TotalHNSCLookupInMemoryCacheMiss => m_TotalHNSCLookupInMemoryCacheMiss;

	internal long TotalHNSCLookupFileSystemCacheHit => m_TotalHNSCLookupFileSystemCacheHit;

	internal long TotalHNSCLookupFileSystemCacheMiss => m_TotalHNSCLookupFileSystemCacheMiss;

	internal long TotalHNSCLookupDatabaseHit => m_TotalHNSCLookupDatabaseHit;

	internal long TotalHNSCLookupDatabaseMiss => m_TotalHNSCLookupDatabaseMiss;

	internal SPSiteCachePerformanceCounter()
	{
		m_TotalSiteIdLookupInMemoryCacheHit = 0L;
		m_TotalSiteIdLookupInMemoryCacheMiss = 0L;
		m_TotalSiteIdLookupFileSystemCacheHit = 0L;
		m_TotalSiteIdLookupFileSystemCacheMiss = 0L;
		m_TotalSiteIdLookupDatabaseHit = 0L;
		m_TotalSiteIdLookupDatabaseMiss = 0L;
		m_TotalWebAppIdLookupInMemoryCacheHit = 0L;
		m_TotalWebAppIdLookupInMemoryCacheMiss = 0L;
		m_TotalWebAppIdLookupFileSystemCacheHit = 0L;
		m_TotalWebAppIdLookupFileSystemCacheMiss = 0L;
		m_TotalWebAppIdLookupDatabaseHit = 0L;
		m_TotalWebAppIdLookupDatabaseMiss = 0L;
		m_TotalHNSCLookupInMemoryCacheHit = 0L;
		m_TotalHNSCLookupInMemoryCacheMiss = 0L;
		m_TotalHNSCLookupFileSystemCacheHit = 0L;
		m_TotalHNSCLookupFileSystemCacheMiss = 0L;
		m_TotalHNSCLookupDatabaseHit = 0L;
		m_TotalHNSCLookupDatabaseMiss = 0L;
	}

	internal void IncrementTotalSiteIdLookupInMemoryCacheHit()
	{
		Interlocked.Increment(ref m_TotalSiteIdLookupInMemoryCacheHit);
	}

	internal void IncrementTotalSiteIdLookupInMemoryCacheMiss()
	{
		Interlocked.Increment(ref m_TotalSiteIdLookupInMemoryCacheMiss);
	}

	internal void IncrementTotalSiteIdLookupFileSystemCacheHit()
	{
		Interlocked.Increment(ref m_TotalSiteIdLookupFileSystemCacheHit);
	}

	internal void IncrementTotalSiteIdLookupFileSystemCacheMiss()
	{
		Interlocked.Increment(ref m_TotalSiteIdLookupFileSystemCacheMiss);
	}

	internal void IncrementTotalSiteIdLookupDatabaseHit()
	{
		Interlocked.Increment(ref m_TotalSiteIdLookupDatabaseHit);
	}

	internal void IncrementTotalSiteIdLookupDatabaseMiss()
	{
		Interlocked.Increment(ref m_TotalSiteIdLookupDatabaseMiss);
	}

	internal void IncrementTotalWebAppIdLookupInMemoryCacheHit()
	{
		Interlocked.Increment(ref m_TotalWebAppIdLookupInMemoryCacheHit);
	}

	internal void IncrementTotalWebAppIdLookupInMemoryCacheMiss()
	{
		Interlocked.Increment(ref m_TotalWebAppIdLookupInMemoryCacheMiss);
	}

	internal void IncrementTotalWebAppIdLookupFileSystemCacheHit()
	{
		Interlocked.Increment(ref m_TotalWebAppIdLookupFileSystemCacheHit);
	}

	internal void IncrementTotalWebAppIdLookupFileSystemCacheMiss()
	{
		Interlocked.Increment(ref m_TotalWebAppIdLookupFileSystemCacheMiss);
	}

	internal void IncrementTotalWebAppIdLookupDatabaseHit()
	{
		Interlocked.Increment(ref m_TotalWebAppIdLookupDatabaseHit);
	}

	internal void IncrementTotalWebAppIdLookupDatabaseMiss()
	{
		Interlocked.Increment(ref m_TotalWebAppIdLookupDatabaseMiss);
	}

	internal void IncrementTotalHNSCLookupInMemoryCacheHit()
	{
		Interlocked.Increment(ref m_TotalHNSCLookupInMemoryCacheHit);
	}

	internal void IncrementTotalHNSCLookupInMemoryCacheMiss()
	{
		Interlocked.Increment(ref m_TotalHNSCLookupInMemoryCacheMiss);
	}

	internal void IncrementTotalHNSCLookupFileSystemCacheHit()
	{
		Interlocked.Increment(ref m_TotalHNSCLookupFileSystemCacheHit);
	}

	internal void IncrementTotalHNSCLookupFileSystemCacheMiss()
	{
		Interlocked.Increment(ref m_TotalHNSCLookupFileSystemCacheMiss);
	}

	internal void IncrementTotalHNSCLookupDatabaseHit()
	{
		Interlocked.Increment(ref m_TotalHNSCLookupDatabaseHit);
	}

	internal void IncrementTotalHNSCLookupDatabaseMiss()
	{
		Interlocked.Increment(ref m_TotalHNSCLookupDatabaseMiss);
	}
}
