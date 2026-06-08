using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class QueryResultPageClick : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int BlockType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime ClickTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ClickType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PageImpressionId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ResultPosition { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SubResultIndex { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TenantId { get; private set; }

	public QueryResultPageClick(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("BlockType", out var value) && value is int)
		{
			BlockType = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ClickTime", out value) && value is DateTime)
		{
			ClickTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("ClickType", out value) && value is int)
		{
			ClickType = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("PageImpressionId", out value))
		{
			PageImpressionId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ResultPosition", out value) && value is int)
		{
			ResultPosition = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SubResultIndex", out value) && value is int)
		{
			SubResultIndex = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("TenantId", out value) && value is Guid)
		{
			TenantId = (Guid)value;
		}
	}
}
