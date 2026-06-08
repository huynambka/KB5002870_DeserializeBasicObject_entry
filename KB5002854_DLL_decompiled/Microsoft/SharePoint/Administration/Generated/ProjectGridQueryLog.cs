using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ProjectGridQueryLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TableName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int RowCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SortColumnCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int GroupColumnCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int FilterColumnCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsFirstSlice { get; private set; }

	public ProjectGridQueryLog(SPLogEventUsageEntry entry)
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
		if (entry.CustomProperties.TryGetValue("TableName", out value))
		{
			TableName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("RowCount", out value) && value is int)
		{
			RowCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SortColumnCount", out value) && value is int)
		{
			SortColumnCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("GroupColumnCount", out value) && value is int)
		{
			GroupColumnCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("FilterColumnCount", out value) && value is int)
		{
			FilterColumnCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("IsFirstSlice", out value) && value is bool)
		{
			IsFirstSlice = (bool)value;
		}
	}
}
