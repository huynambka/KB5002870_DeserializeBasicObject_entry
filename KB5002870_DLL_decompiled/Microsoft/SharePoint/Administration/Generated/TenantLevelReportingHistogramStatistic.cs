using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class TenantLevelReportingHistogramStatistic : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Name { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TenantId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Bucket { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double Value { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime LoggerRunTime { get; private set; }

	public TenantLevelReportingHistogramStatistic(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Name", out var value))
		{
			Name = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TenantId", out value))
		{
			TenantId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Bucket", out value))
		{
			Bucket = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Value", out value) && value is double)
		{
			Value = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("LoggerRunTime", out value) && value is DateTime)
		{
			LoggerRunTime = (DateTime)value;
		}
	}
}
