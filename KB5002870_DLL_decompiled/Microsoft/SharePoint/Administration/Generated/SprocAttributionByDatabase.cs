using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SprocAttributionByDatabase : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string DatabaseName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SprocName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Type { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TypeDescription { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SqlHandle { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime CacheTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime LastExecutionTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ExecutionCount { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalWorkerTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LastWorkerTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MinWorkerTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MaxWorkerTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalPhysicalReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LastPhysicalReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MinPhysicalReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MaxPhysicalReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalLogicalWrites { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LastLogicalWrites { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MinLogicalWrites { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MaxLogicalWrites { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalLogicalReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LastLogicalReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MinLogicalReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MaxLogicalReads { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalElapsedTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long LastElapsedTIme { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MinElapsedTime { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long MaxElapsedTIme { get; private set; }

	public SprocAttributionByDatabase(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("DatabaseName", out var value))
		{
			DatabaseName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SprocName", out value))
		{
			SprocName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Type", out value))
		{
			Type = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TypeDescription", out value))
		{
			TypeDescription = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SqlHandle", out value))
		{
			SqlHandle = value as string;
		}
		if (entry.CustomProperties.TryGetValue("CacheTime", out value) && value is DateTime)
		{
			CacheTime = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("LastExecutionTime", out value) && value is DateTime)
		{
			LastExecutionTime = (DateTime)value;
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
		if (entry.CustomProperties.TryGetValue("MinWorkerTime", out value) && value is long)
		{
			MinWorkerTime = (long)value;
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
		if (entry.CustomProperties.TryGetValue("MinPhysicalReads", out value) && value is long)
		{
			MinPhysicalReads = (long)value;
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
		if (entry.CustomProperties.TryGetValue("MinLogicalWrites", out value) && value is long)
		{
			MinLogicalWrites = (long)value;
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
		if (entry.CustomProperties.TryGetValue("MinLogicalReads", out value) && value is long)
		{
			MinLogicalReads = (long)value;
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
		if (entry.CustomProperties.TryGetValue("MinElapsedTime", out value) && value is long)
		{
			MinElapsedTime = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("MaxElapsedTIme", out value) && value is long)
		{
			MaxElapsedTIme = (long)value;
		}
	}
}
