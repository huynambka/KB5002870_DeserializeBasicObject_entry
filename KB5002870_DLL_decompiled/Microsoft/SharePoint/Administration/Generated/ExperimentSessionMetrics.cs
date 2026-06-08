using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ExperimentSessionMetrics : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ExperimentId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ModelId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsTreatment { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TenantId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UserId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime SessionTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string MetricType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double Value { get; private set; }

	public ExperimentSessionMetrics(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ExperimentId", out var value) && value is Guid)
		{
			ExperimentId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("ModelId", out value) && value is Guid)
		{
			ModelId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("IsTreatment", out value) && value is bool)
		{
			IsTreatment = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("TenantId", out value))
		{
			TenantId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("UserId", out value))
		{
			UserId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SessionTime", out value) && value is DateTime)
		{
			SessionTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("MetricType", out value))
		{
			MetricType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Value", out value) && value is double)
		{
			Value = (double)value;
		}
	}
}
