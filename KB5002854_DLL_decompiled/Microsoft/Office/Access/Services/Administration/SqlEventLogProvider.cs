using System;
using System.Data;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.Administration;

internal class SqlEventLogProvider : SqlStatsProvider
{
	private const string EventLogQuery = "\r\n\t\t\tSELECT \r\n\t\t\t\tdatabase_name,\r\n\t\t\t\tstart_time,\r\n\t\t\t\tend_time,\r\n\t\t\t\tevent_category,\r\n\t\t\t\tevent_type,\r\n\t\t\t\tevent_subtype,\r\n\t\t\t\tevent_subtype_desc,\r\n\t\t\t\tseverity,\r\n\t\t\t\tevent_count,\r\n\t\t\t\tdescription\r\n\t\t\tFROM\r\n\t\t\t\tsys.event_log\r\n\t\t\tWHERE\r\n\t\t\t\tstart_time > {0} AND\r\n\t\t\t\tstart_time <= {1}\r\n\t\t\tORDER BY\r\n\t\t\t\tstart_time desc,\r\n\t\t\t\tdatabase_name,\r\n\t\t\t\tevent_type,\r\n\t\t\t\tevent_subtype";

	public const string JobName = "SqlEventLogProvider";

	public override string DisplayName => StringManager.GetString(StringManager.StringId.Title_SqlEventLogProvider);

	public override string Description => StringManager.GetString(StringManager.StringId.Description_SqlEventLogProvider);

	public SqlEventLogProvider()
	{
	}

	public SqlEventLogProvider(SPService service)
		: base("SqlEventLogProvider", service)
	{
	}

	public override void ProcessDataRecord(IDatabaseServerConfiguration server, IDataRecord record)
	{
		string text = (string)record["description"];
		if (text != null && text.Length > 4000)
		{
			text = text.Substring(0, 4000);
		}
		SqlEventLogUsageProvider.WriteUsageEntry(server.ServerReferenceId, server.ServerName, record["database_name"] as string, (DateTime)record["start_time"], (DateTime)record["end_time"], (string)record["event_category"], (string)record["event_type"], (int)record["event_subtype"], (string)record["event_subtype_desc"], (int)record["severity"], (int)record["event_count"], text);
	}

	public override SqlString GetCommand(DateTime timeRangeStart, DateTime timeRangeEnd)
	{
		SqlString sqlString = SqlString.Value(timeRangeStart.ToString());
		SqlString sqlString2 = SqlString.Value(timeRangeEnd.ToString());
		return SqlString.Format("\r\n\t\t\tSELECT \r\n\t\t\t\tdatabase_name,\r\n\t\t\t\tstart_time,\r\n\t\t\t\tend_time,\r\n\t\t\t\tevent_category,\r\n\t\t\t\tevent_type,\r\n\t\t\t\tevent_subtype,\r\n\t\t\t\tevent_subtype_desc,\r\n\t\t\t\tseverity,\r\n\t\t\t\tevent_count,\r\n\t\t\t\tdescription\r\n\t\t\tFROM\r\n\t\t\t\tsys.event_log\r\n\t\t\tWHERE\r\n\t\t\t\tstart_time > {0} AND\r\n\t\t\t\tstart_time <= {1}\r\n\t\t\tORDER BY\r\n\t\t\t\tstart_time desc,\r\n\t\t\t\tdatabase_name,\r\n\t\t\t\tevent_type,\r\n\t\t\t\tevent_subtype", sqlString, sqlString2);
	}

	public override void UpdatePerfCounters(long startTicks, long rowCount)
	{
		ULS.SendTraceTag(2883724u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SqlEventLogProvider : Updating [PCID.AsDalPlaceHolder5] and [PCID.AsDalPlaceHolder4] to indicate time spent (in mS).");
		PerfmonUtilities.SetDurationMilliseconds(PCID.AsDalPlaceHolder5, PCID.AsDalPlaceHolder4, startTicks);
		ULS.SendTraceTag(2883725u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SqlEventLogProvider : Updating [PCID.AsDalPlaceHolder6] with rowCount.");
		ULS.PerfmonSet(PCID.AsDalPlaceHolder6, rowCount);
	}
}
