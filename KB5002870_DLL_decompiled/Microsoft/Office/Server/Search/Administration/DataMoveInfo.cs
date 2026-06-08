using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class DataMoveInfo
{
	public readonly DataMoveType Type;

	public readonly string TableName;

	public readonly string PartitionKey;

	public readonly string BatchingColumn;

	public List<string> ExcludedColumns;

	public Dictionary<string, int> StaticValueColumns;

	private int documentCount;

	private int percentOfPartition;

	private TimeSpan estimatedDuration;

	public int PercentOfPartition => percentOfPartition;

	public TimeSpan EstimatedDuration => estimatedDuration;

	public static DataMoveInfo PartitionedTable(string tableName, string partitionKey, string batchingColumn, int percentOfPartition, int documentCount, int documentMovesPerSecond)
	{
		return new DataMoveInfo(DataMoveType.PartitionedTable, tableName, partitionKey, batchingColumn, percentOfPartition, documentCount, documentMovesPerSecond);
	}

	public static DataMoveInfo AdminUpdate()
	{
		return new DataMoveInfo(DataMoveType.AdminUpdate, string.Empty, string.Empty, string.Empty, 0, 0, 0);
	}

	private DataMoveInfo(DataMoveType type, string tableName, string partitionKey, string batchingColumn, int percentOfPartition, int documentCount, int documentMovesPerSecond)
	{
		Type = type;
		TableName = tableName;
		PartitionKey = partitionKey;
		BatchingColumn = batchingColumn;
		ExcludedColumns = new List<string>();
		StaticValueColumns = new Dictionary<string, int>();
		this.documentCount = documentCount;
		this.percentOfPartition = percentOfPartition;
		estimatedDuration = new TimeSpan(0L);
		if (documentMovesPerSecond > 0)
		{
			int num = (int)((double)documentCount / (double)documentMovesPerSecond);
			long num2 = 10000000L * (long)num;
			long ticks = num2 * this.percentOfPartition / 100;
			estimatedDuration = new TimeSpan(ticks);
		}
	}

	public void ExcludeColumn(string columnName)
	{
		ExcludedColumns.Add(columnName);
	}

	public void SetColumnValue(string columnName, int value)
	{
		StaticValueColumns.Add(columnName, value);
	}

	public void SetProgressEstimate(int percentOfPartition, TimeSpan estimatedDuration)
	{
		this.percentOfPartition = percentOfPartition;
		this.estimatedDuration = estimatedDuration;
	}
}
