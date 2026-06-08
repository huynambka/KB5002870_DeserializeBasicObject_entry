using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.Administration;

internal class SqlEventLogEntry : SPUsageEntry, ISerializableUsageEntry
{
	public override Type ParentType => typeof(SqlEventLogUsageProvider);

	public string ServerId { get; set; }

	public string ServerName { get; set; }

	public string DatabaseName { get; set; }

	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; set; }

	public string EventCategory { get; set; }

	public string EventType { get; set; }

	public int EventSubtype { get; set; }

	public string EventSubtypeDescription { get; set; }

	public int Severity { get; set; }

	public int EventCount { get; set; }

	public string Description { get; set; }

	public SqlEventLogEntry()
	{
	}

	public SqlEventLogEntry(object[] values)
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
		info.AddValue("event_category", (object)EventCategory);
		info.AddValue("event_type", (object)EventType);
		info.AddValue("event_subtype", (object)EventSubtype);
		info.AddValue("event_subtype_desc", (object)EventSubtypeDescription);
		info.AddValue("severity", (object)Severity);
		info.AddValue("event_count", (object)EventCount);
		info.AddValue("description", (object)Description);
	}

	private void Initialize(IList<object> values, int index)
	{
		ServerId = SqlStatsColumns.GetValue<string>(values, index++);
		ServerName = SqlStatsColumns.GetValue<string>(values, index++);
		DatabaseName = SqlStatsColumns.GetValue<string>(values, index++);
		StartTime = SqlStatsColumns.GetValue<DateTime>(values, index++);
		EndTime = SqlStatsColumns.GetValue<DateTime>(values, index++);
		EventCategory = SqlStatsColumns.GetValue<string>(values, index++);
		EventType = SqlStatsColumns.GetValue<string>(values, index++);
		EventSubtype = SqlStatsColumns.GetValue<int>(values, index++);
		EventSubtypeDescription = SqlStatsColumns.GetValue<string>(values, index++);
		Severity = SqlStatsColumns.GetValue<int>(values, index++);
		EventCount = SqlStatsColumns.GetValue<int>(values, index++);
		Description = SqlStatsColumns.GetValue<string>(values, index++);
	}
}
