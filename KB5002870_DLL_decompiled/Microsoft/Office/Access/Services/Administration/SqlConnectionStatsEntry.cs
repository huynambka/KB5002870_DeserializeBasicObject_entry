using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.Administration;

internal class SqlConnectionStatsEntry : SPUsageEntry, ISerializableUsageEntry
{
	public override Type ParentType => typeof(SqlConnectionStatsUsageProvider);

	public int ConnectionFailureCount { get; set; }

	public string DatabaseName { get; set; }

	public DateTime EndTime { get; set; }

	public string ServerName { get; set; }

	public string ServerId { get; set; }

	public DateTime StartTime { get; set; }

	public int SuccessCount { get; set; }

	public int TerminatedConnectionCount { get; set; }

	public int ThrottledConnectionCount { get; set; }

	public int TotalFailureCount { get; set; }

	public SqlConnectionStatsEntry()
	{
	}

	public SqlConnectionStatsEntry(object[] values)
		: base(values)
	{
		Initialize(values, SPUsageEntry.CommonColumnCount);
	}

	public void GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("ServerId", (object)ServerId);
		info.AddValue("ServerName", (object)ServerName);
		info.AddValue("database_name", (object)DatabaseName);
		info.AddValue("start_time", (object)StartTime);
		info.AddValue("end_time", (object)EndTime);
		info.AddValue("success_count", (object)SuccessCount);
		info.AddValue("total_failure_count", (object)TotalFailureCount);
		info.AddValue("connection_failure_count", (object)ConnectionFailureCount);
		info.AddValue("terminated_connection_count", (object)TerminatedConnectionCount);
		info.AddValue("throttled_connection_count", (object)ThrottledConnectionCount);
	}

	private void Initialize(IList<object> values, int index)
	{
		ServerId = SqlStatsColumns.GetValue<string>(values, index++);
		ServerName = SqlStatsColumns.GetValue<string>(values, index++);
		DatabaseName = SqlStatsColumns.GetValue<string>(values, index++);
		StartTime = SqlStatsColumns.GetValue<DateTime>(values, index++);
		EndTime = SqlStatsColumns.GetValue<DateTime>(values, index++);
		SuccessCount = SqlStatsColumns.GetValue<int>(values, index++);
		TotalFailureCount = SqlStatsColumns.GetValue<int>(values, index++);
		ConnectionFailureCount = SqlStatsColumns.GetValue<int>(values, index++);
		TerminatedConnectionCount = SqlStatsColumns.GetValue<int>(values, index++);
		ThrottledConnectionCount = SqlStatsColumns.GetValue<int>(values, index++);
	}
}
