using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ComplianceTagWorkloadInfoLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TenantId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TagId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TagName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Workload { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long Count { get; private set; }

	public ComplianceTagWorkloadInfoLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("TenantId", out var value) && value is Guid)
		{
			TenantId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("TagId", out value) && value is Guid)
		{
			TagId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("TagName", out value))
		{
			TagName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Workload", out value))
		{
			Workload = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Count", out value) && value is long)
		{
			Count = (long)value;
		}
	}
}
