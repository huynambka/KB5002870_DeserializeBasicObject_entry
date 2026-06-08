using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class OfflineOfficeGraphQuery : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long UserId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime QueryTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string QueryId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TenantId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string QueryString { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ClientType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SourcePageName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ImpressionElement { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime AggregationTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ModelId { get; private set; }

	public OfflineOfficeGraphQuery(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("UserId", out var value) && value is long)
		{
			UserId = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("QueryTime", out value) && value is DateTime)
		{
			QueryTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("QueryId", out value))
		{
			QueryId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TenantId", out value) && value is Guid)
		{
			TenantId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("QueryString", out value))
		{
			QueryString = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ClientType", out value))
		{
			ClientType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SourcePageName", out value))
		{
			SourcePageName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ImpressionElement", out value))
		{
			ImpressionElement = value as string;
		}
		if (entry.CustomProperties.TryGetValue("AggregationTime", out value) && value is DateTime)
		{
			AggregationTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("ModelId", out value) && value is Guid)
		{
			ModelId = (Guid)value;
		}
	}
}
