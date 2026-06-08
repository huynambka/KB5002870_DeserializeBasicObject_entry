using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class MonitoredScopeStatistics : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid AppRequestId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ClaimCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long CpuCycles { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int CurrentOperationCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double ExecutionTimeMilliseconds { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string FileLevel { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int HostBlobDataCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MemoryUsage { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Name { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string OtherData { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int ServiceCallCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SPRequestCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SqlQueryCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long SqlQueryTimeMilliseconds { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int WebPartEventCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ULSTagId { get; private set; }

	public MonitoredScopeStatistics(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("AppRequestId", out var value) && value is Guid)
		{
			AppRequestId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("ClaimCount", out value) && value is int)
		{
			ClaimCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("CpuCycles", out value) && value is long)
		{
			CpuCycles = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CurrentOperationCount", out value) && value is int)
		{
			CurrentOperationCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ExecutionTimeMilliseconds", out value) && value is double)
		{
			ExecutionTimeMilliseconds = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("FileLevel", out value))
		{
			FileLevel = value as string;
		}
		if (entry.CustomProperties.TryGetValue("HostBlobDataCount", out value) && value is int)
		{
			HostBlobDataCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("MemoryUsage", out value) && value is long)
		{
			MemoryUsage = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("Name", out value))
		{
			Name = value as string;
		}
		if (entry.CustomProperties.TryGetValue("OtherData", out value))
		{
			OtherData = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ServiceCallCount", out value) && value is int)
		{
			ServiceCallCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SPRequestCount", out value) && value is int)
		{
			SPRequestCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SqlQueryCount", out value) && value is int)
		{
			SqlQueryCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SqlQueryTimeMilliseconds", out value) && value is long)
		{
			SqlQueryTimeMilliseconds = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("WebPartEventCount", out value) && value is int)
		{
			WebPartEventCount = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ULSTagId", out value) && value is long)
		{
			ULSTagId = (long)value;
		}
	}
}
