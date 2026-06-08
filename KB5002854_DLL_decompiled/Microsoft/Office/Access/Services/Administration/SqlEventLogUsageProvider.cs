using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.Administration;

internal class SqlEventLogUsageProvider : SPUsageProvider
{
	private const string UsageTableName = "SqlEventLog";

	private readonly Lazy<List<SPColumnDefinition>> m_columns;

	public override string TableName => "SqlEventLog";

	public override IList<SPColumnDefinition> Columns => m_columns.Value;

	public override string Description => StringManager.GetString(StringManager.StringId.Description_SqlEventLogUsageProvider);

	public override string DisplayName => StringManager.GetString(StringManager.StringId.Title_SqlEventLogUsageProvider);

	public override Type UsageEntryType => typeof(SqlEventLogEntry);

	public SqlEventLogUsageProvider()
	{
		m_columns = new Lazy<List<SPColumnDefinition>>(GetColumns);
	}

	public SqlEventLogUsageProvider(SPFarm farm)
		: base(farm)
	{
		m_columns = new Lazy<List<SPColumnDefinition>>(GetColumns);
	}

	private static List<SPColumnDefinition> GetColumns()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		List<SPColumnDefinition> list = new List<SPColumnDefinition>();
		list.Add(new SPColumnDefinition("ServerId", SqlDbType.NVarChar, 128));
		list.Add(new SPColumnDefinition("ServerName", SqlDbType.NVarChar, 128));
		list.Add(new SPColumnDefinition("database_name", SqlDbType.NVarChar, 128));
		list.Add(new SPColumnDefinition("start_time", SqlDbType.DateTime2));
		list.Add(new SPColumnDefinition("end_time", SqlDbType.DateTime2));
		list.Add(new SPColumnDefinition("event_category", SqlDbType.NVarChar, 128));
		list.Add(new SPColumnDefinition("event_type", SqlDbType.NVarChar, 128));
		list.Add(new SPColumnDefinition("event_subtype", SqlDbType.Int));
		list.Add(new SPColumnDefinition("event_subtype_desc", SqlDbType.NVarChar, 128));
		list.Add(new SPColumnDefinition("severity", SqlDbType.Int));
		list.Add(new SPColumnDefinition("event_count", SqlDbType.Int));
		list.Add(new SPColumnDefinition("description", SqlDbType.NVarChar, 4000));
		return list;
	}

	internal static void WriteUsageEntry(Guid serverId, string serverName, string databaseName, DateTime startTime, DateTime endTime, string eventCategory, string eventType, int eventSubtype, string eventSubtypeDescription, int severity, int eventCount, string description)
	{
		SPUsageManager local = SPUsageManager.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			SqlEventLogEntry sqlEventLogEntry = new SqlEventLogEntry();
			sqlEventLogEntry.ServerId = serverId.ToString();
			sqlEventLogEntry.ServerName = serverName;
			sqlEventLogEntry.DatabaseName = databaseName;
			sqlEventLogEntry.StartTime = startTime;
			sqlEventLogEntry.EndTime = endTime;
			sqlEventLogEntry.EventCategory = eventCategory;
			sqlEventLogEntry.EventType = eventType;
			sqlEventLogEntry.EventSubtype = eventSubtype;
			sqlEventLogEntry.EventSubtypeDescription = eventSubtypeDescription;
			sqlEventLogEntry.Severity = severity;
			sqlEventLogEntry.EventCount = eventCount;
			sqlEventLogEntry.Description = description;
			SqlEventLogEntry sqlEventLogEntry2 = sqlEventLogEntry;
			if (!local.LogUsage((SPUsageEntry)(object)sqlEventLogEntry2))
			{
				ULS.SendTraceTag(2883726u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Medium, "SqlEventLogUsageProvider: Writing usage log failed.");
			}
		}
	}

	public static void Register()
	{
		ULS.SendTraceTag(2883727u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "Enabling SqlEventLogUsageProvider");
		SqlEventLogUsageProvider local = SPUsageDefinition.GetLocal<SqlEventLogUsageProvider>();
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			((SPUsageDefinition)local).Enabled = true;
			((SPPersistedObject)local).Update();
			ULS.SendTraceTag(2883728u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "SqlEventLogUsageProvider succesfully enabled");
		}
		else
		{
			ULS.SendTraceTag(2883729u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "SqlEventLogUsageProvider instance could not be found. Usage Provider could not be enabled.");
		}
	}

	public override SPUsageEntry ParseLogFileEntry(object[] values)
	{
		return (SPUsageEntry)(object)new SqlEventLogEntry(values);
	}
}
