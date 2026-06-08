using System.Threading;

namespace Microsoft.SharePoint.Administration;

internal class SPCachePerformanceProvider
{
	private long memoryCacheCount;

	private long fileCacheCount;

	private long dbReadCount;

	private long cacheClearCount;

	private long dbUpdateCount;

	private long fileUpdateCount;

	private long memoryUpdateCount;

	private long totalReadOperationCount;

	private long totalSLAReadOperationCount;

	private long totalWriteOperationCount;

	private long totalSLAWriteOperationCount;

	internal SPCachePerformanceProvider()
	{
		memoryCacheCount = (fileCacheCount = (dbReadCount = (cacheClearCount = 0L)));
		dbUpdateCount = (fileUpdateCount = (memoryUpdateCount = 0L));
		totalReadOperationCount = (totalSLAReadOperationCount = 0L);
		totalWriteOperationCount = (totalSLAWriteOperationCount = 0L);
	}

	internal void IncrementMemoryCacheCounter()
	{
		Interlocked.Increment(ref memoryCacheCount);
	}

	internal void IncrementFileCacheCounter()
	{
		Interlocked.Increment(ref fileCacheCount);
	}

	internal void IncrementDBReadCounter()
	{
		Interlocked.Increment(ref dbReadCount);
	}

	internal void IncrementCacheClearCounter()
	{
		Interlocked.Increment(ref cacheClearCount);
	}

	internal void IncrementDBUpdateCounter()
	{
		Interlocked.Increment(ref dbUpdateCount);
	}

	internal void IncrementFileUpdateCounter()
	{
		Interlocked.Increment(ref fileUpdateCount);
	}

	internal void IncrementMemoryUpdateCounter()
	{
		Interlocked.Increment(ref memoryUpdateCount);
	}

	internal void IncrementTotalReadOperationCounter()
	{
		Interlocked.Increment(ref totalReadOperationCount);
	}

	internal void IncrementTotalSLAReadOperationCounter()
	{
		Interlocked.Increment(ref totalSLAReadOperationCount);
	}

	internal void IncrementTotalWriteOperationCounter()
	{
		Interlocked.Increment(ref totalWriteOperationCount);
	}

	internal void IncrementTotalSLAWriteOperationCounter()
	{
		Interlocked.Increment(ref totalSLAWriteOperationCount);
	}

	internal long GetMemoryCacheCounter()
	{
		return memoryCacheCount;
	}

	internal long GetFileCacheCounter()
	{
		return fileCacheCount;
	}

	internal long GetDBReadCounter()
	{
		return dbReadCount;
	}

	internal long GetCacheClearCounter()
	{
		return cacheClearCount;
	}

	internal long GetFileUpdateCounter()
	{
		return fileUpdateCount;
	}

	internal long GetDBUpdateCounter()
	{
		return dbUpdateCount;
	}

	internal long GetMemoryUpdateCounter()
	{
		return memoryUpdateCount;
	}

	internal long GetTotalReadOperationCounter()
	{
		return totalReadOperationCount;
	}

	internal long GetTotalSLAReadOperationCounter()
	{
		return totalSLAReadOperationCount;
	}

	internal long GetTotalWriteOperationCounter()
	{
		return totalWriteOperationCount;
	}

	internal long GetTotalSLAWriteOperationCounter()
	{
		return totalSLAWriteOperationCount;
	}
}
