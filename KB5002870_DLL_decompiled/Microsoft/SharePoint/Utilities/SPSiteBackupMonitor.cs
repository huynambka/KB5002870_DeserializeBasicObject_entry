using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SPSiteBackupMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
{
	public string Name => "Site Backup Monitor";

	public object Value => null;

	public string Description => "Record performance data related to site backup";

	public bool ValueIsExcessive => false;

	public long SiteBackupTimeMs { get; set; }

	public long SiteBackupSqlQueryCount { get; set; }

	public long RowBackupTimeMs { get; set; }

	public long TotalRowCount { get; set; }

	public int TotalTableCount { get; set; }

	public long StreamBackupTimeMs { get; set; }

	public long TotalStreamCount { get; set; }

	public long NullAbsIdStreamCount { get; set; }

	public List<string> BackupSchemaNames { get; set; }

	internal IList<string> UpdatableBackupSchemaNames => BackupSchemaNames;

	public SPSiteBackupMonitor()
	{
		BackupSchemaNames = new List<string>();
	}

	void IDisposable.Dispose()
	{
	}

	public string RenderValueForWeb()
	{
		return "";
	}
}
