using System;
using System.Diagnostics;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing;

internal class BlobCacheRequestMonitor : IDisposable
{
	private bool stillActive = true;

	private int perfHandle;

	private Stopwatch stopwatch;

	public BlobCacheRequestMonitor(int perfHandle, string localPath)
	{
		this.perfHandle = perfHandle;
		ULS.PerfmonInstanceIncrement(this.perfHandle, PCID.CmsInstanceBlobCacheCurrentRequests_RawCount, 1L);
		if (localPath != null && (localPath.EndsWith(".JS", StringComparison.OrdinalIgnoreCase) || localPath.EndsWith(".CSS", StringComparison.OrdinalIgnoreCase)))
		{
			stopwatch = Stopwatch.StartNew();
		}
	}

	~BlobCacheRequestMonitor()
	{
		Done();
	}

	public void Dispose()
	{
		Done();
		GC.SuppressFinalize(this);
	}

	private void Done()
	{
		if (stillActive)
		{
			if (stopwatch != null && stopwatch.IsRunning)
			{
				stopwatch.Stop();
				ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheAvgJSCSSRequestTime_AverageTimer, stopwatch.ElapsedTicks);
				ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheAvgJSCSSRequestTime_AverageBase, 1L);
			}
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheCurrentRequests_RawCount, -1L);
			stillActive = false;
		}
	}
}
