using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SqlServerQueryStats : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SqlServerName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DatabaseName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int IsSqlAzure { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int IsReadOnlyIntent { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SprocName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string QueryName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SqlHandle { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int StartOffset { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int EndOffset { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string QueryHash { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string QueryPlanHash { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long PlanGenerationNum { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime CreationTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime LastExecutionTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int TimezoneOffsetSeconds { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ExecutionCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalWorkerTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LastWorkerTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MaxWorkerTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalPhysicalReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LastPhysicalReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MaxPhysicalReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalLogicalWrites { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LastLogicalWrites { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MaxLogicalWrites { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalLogicalReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LastLogicalReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MaxLogicalReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalElapsedTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LastElapsedTIme { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MaxElapsedTIme { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalRows { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LastRows { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MaxRows { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string UnhashedQueryText { get; private set; }

	public SqlServerQueryStats(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("SqlServerName", out var value))
		{
			SqlServerName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("DatabaseName", out value))
		{
			DatabaseName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IsSqlAzure", out value) && value is int)
		{
			IsSqlAzure = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("IsReadOnlyIntent", out value) && value is int)
		{
			IsReadOnlyIntent = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("SprocName", out value))
		{
			SprocName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("QueryName", out value))
		{
			QueryName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SqlHandle", out value))
		{
			SqlHandle = value as string;
		}
		if (entry.CustomProperties.TryGetValue("StartOffset", out value) && value is int)
		{
			StartOffset = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("EndOffset", out value) && value is int)
		{
			EndOffset = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("QueryHash", out value))
		{
			QueryHash = value as string;
		}
		if (entry.CustomProperties.TryGetValue("QueryPlanHash", out value))
		{
			QueryPlanHash = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PlanGenerationNum", out value) && value is long)
		{
			PlanGenerationNum = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CreationTime", out value) && value is DateTime)
		{
			CreationTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("LastExecutionTime", out value) && value is DateTime)
		{
			LastExecutionTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("TimezoneOffsetSeconds", out value) && value is int)
		{
			TimezoneOffsetSeconds = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ExecutionCount", out value) && value is long)
		{
			ExecutionCount = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalWorkerTime", out value) && value is long)
		{
			TotalWorkerTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("LastWorkerTime", out value) && value is long)
		{
			LastWorkerTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MaxWorkerTime", out value) && value is long)
		{
			MaxWorkerTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalPhysicalReads", out value) && value is long)
		{
			TotalPhysicalReads = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("LastPhysicalReads", out value) && value is long)
		{
			LastPhysicalReads = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MaxPhysicalReads", out value) && value is long)
		{
			MaxPhysicalReads = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalLogicalWrites", out value) && value is long)
		{
			TotalLogicalWrites = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("LastLogicalWrites", out value) && value is long)
		{
			LastLogicalWrites = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MaxLogicalWrites", out value) && value is long)
		{
			MaxLogicalWrites = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalLogicalReads", out value) && value is long)
		{
			TotalLogicalReads = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("LastLogicalReads", out value) && value is long)
		{
			LastLogicalReads = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MaxLogicalReads", out value) && value is long)
		{
			MaxLogicalReads = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalElapsedTime", out value) && value is long)
		{
			TotalElapsedTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("LastElapsedTIme", out value) && value is long)
		{
			LastElapsedTIme = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MaxElapsedTIme", out value) && value is long)
		{
			MaxElapsedTIme = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalRows", out value) && value is long)
		{
			TotalRows = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("LastRows", out value) && value is long)
		{
			LastRows = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MaxRows", out value) && value is long)
		{
			MaxRows = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("UnhashedQueryText", out value))
		{
			UnhashedQueryText = value as string;
		}
	}
}
