using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SCInsightsSharePointLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TenantId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DataType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long Data { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalSize { get; private set; }

	public SCInsightsSharePointLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("TenantId", out var value) && value is Guid)
		{
			TenantId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("DataType", out value))
		{
			DataType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Data", out value) && value is long)
		{
			Data = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalSize", out value) && value is long)
		{
			TotalSize = (long)value;
		}
	}
}
