using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ProjectCustomFieldFilterDalPerformanceLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int LocalCFsDisplayedCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int EnterpriseCFSDisplayedCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime CFSQLQueryStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime CFSQLQueryEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool CFSQLQueryFailed { get; private set; }

	public ProjectCustomFieldFilterDalPerformanceLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("SiteId", out var value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteUrl", out value))
		{
			SiteUrl = value as string;
		}
		if (entry.CustomProperties.TryGetValue("LocalCFsDisplayedCount", out value) && value is int)
		{
			LocalCFsDisplayedCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("EnterpriseCFSDisplayedCount", out value) && value is int)
		{
			EnterpriseCFSDisplayedCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CFSQLQueryStart", out value) && value is DateTime)
		{
			CFSQLQueryStart = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("CFSQLQueryEnd", out value) && value is DateTime)
		{
			CFSQLQueryEnd = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("CFSQLQueryFailed", out value) && value is bool)
		{
			CFSQLQueryFailed = (bool)value;
		}
	}
}
