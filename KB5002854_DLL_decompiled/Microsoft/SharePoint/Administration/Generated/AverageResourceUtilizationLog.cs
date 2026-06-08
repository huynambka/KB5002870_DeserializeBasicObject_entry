using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class AverageResourceUtilizationLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ServerName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DatabaseName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SPROCName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string QueryHash { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SQLQueryText { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long IntervalId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long PlanId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long QueryId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime QueryStartTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime QueryEndTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AverageLogBytesUsed { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AverageNumPhysicalIOReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AverageQueryMaxUsedMemory { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AverageLogicalIOReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AverageDuration { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long CountofCompiles { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long CountofExecutions { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AverageCompileDuration { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AverageCPUUsage { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AverageLogicalWrites { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AverageTempDBSpaceUsed { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public double AverageRowCount { get; private set; }

	public AverageResourceUtilizationLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ServerName", out var value))
		{
			ServerName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DatabaseName", out value))
		{
			DatabaseName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SPROCName", out value))
		{
			SPROCName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("QueryHash", out value))
		{
			QueryHash = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SQLQueryText", out value))
		{
			SQLQueryText = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IntervalId", out value) && value is long)
		{
			IntervalId = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("PlanId", out value) && value is long)
		{
			PlanId = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("QueryId", out value) && value is long)
		{
			QueryId = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("QueryStartTime", out value) && value is DateTime)
		{
			QueryStartTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("QueryEndTime", out value) && value is DateTime)
		{
			QueryEndTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("AverageLogBytesUsed", out value) && value is double)
		{
			AverageLogBytesUsed = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("AverageNumPhysicalIOReads", out value) && value is double)
		{
			AverageNumPhysicalIOReads = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("AverageQueryMaxUsedMemory", out value) && value is double)
		{
			AverageQueryMaxUsedMemory = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("AverageLogicalIOReads", out value) && value is double)
		{
			AverageLogicalIOReads = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("AverageDuration", out value) && value is double)
		{
			AverageDuration = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("CountofCompiles", out value) && value is long)
		{
			CountofCompiles = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CountofExecutions", out value) && value is long)
		{
			CountofExecutions = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("AverageCompileDuration", out value) && value is double)
		{
			AverageCompileDuration = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("AverageCPUUsage", out value) && value is double)
		{
			AverageCPUUsage = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("AverageLogicalWrites", out value) && value is double)
		{
			AverageLogicalWrites = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("AverageTempDBSpaceUsed", out value) && value is double)
		{
			AverageTempDBSpaceUsed = (double)value;
		}
		if (entry.CustomProperties.TryGetValue("AverageRowCount", out value) && value is double)
		{
			AverageRowCount = (double)value;
		}
	}
}
