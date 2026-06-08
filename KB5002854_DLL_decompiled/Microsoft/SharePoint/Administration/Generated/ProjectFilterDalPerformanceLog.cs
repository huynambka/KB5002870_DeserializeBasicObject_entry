using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ProjectFilterDalPerformanceLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ViewUid { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DataSetName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TableName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int FieldsQueriedCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ServerSideFiltersCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int LocalCFServerSideFiltersCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int EnterpriseCFServerSideFiltersCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int LocalCFsUsedCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int EnterpriseCFsUsedCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime SQLQueryStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime SQLQueryEnd { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool SQLQueryFailed { get; private set; }

	public ProjectFilterDalPerformanceLog(SPLogEventUsageEntry entry)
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
		if (entry.CustomProperties.TryGetValue("ViewUid", out value) && value is Guid)
		{
			ViewUid = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("DataSetName", out value))
		{
			DataSetName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TableName", out value))
		{
			TableName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("FieldsQueriedCount", out value) && value is int)
		{
			FieldsQueriedCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ServerSideFiltersCount", out value) && value is int)
		{
			ServerSideFiltersCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("LocalCFServerSideFiltersCount", out value) && value is int)
		{
			LocalCFServerSideFiltersCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("EnterpriseCFServerSideFiltersCount", out value) && value is int)
		{
			EnterpriseCFServerSideFiltersCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("LocalCFsUsedCount", out value) && value is int)
		{
			LocalCFsUsedCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("EnterpriseCFsUsedCount", out value) && value is int)
		{
			EnterpriseCFsUsedCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SQLQueryStart", out value) && value is DateTime)
		{
			SQLQueryStart = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("SQLQueryEnd", out value) && value is DateTime)
		{
			SQLQueryEnd = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("SQLQueryFailed", out value) && value is bool)
		{
			SQLQueryFailed = (bool)value;
		}
	}
}
