using System;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPSiteRestoreMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
{
	public string Name => "Site Restore Monitor";

	public object Value => null;

	public string Description => "Record performance data related to site restore";

	public bool ValueIsExcessive => false;

	public long SiteRestoreTimeMs { get; set; }

	public long SiteRestoreSqlQueryCount { get; set; }

	public long RowRestoreTimeMs { get; set; }

	public long TotalRowCount { get; set; }

	public int TotalTableCount { get; set; }

	public long StreamRestoreTimeMs { get; set; }

	public long TotalStreamCount { get; set; }

	void IDisposable.Dispose()
	{
	}

	public string RenderValueForWeb()
	{
		return "";
	}
}
