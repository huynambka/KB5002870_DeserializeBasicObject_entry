using System;
using System.Data;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.Administration;

internal class SqlConnectionStatsProvider : SqlStatsProvider
{
	private const string DatabaseConnectionStatsQuery = "\r\n\t\t\tSELECT\r\n\t\t\t\tdatabase_name,\r\n\t\t\t\tstart_time,\r\n\t\t\t\tend_time,\r\n\t\t\t\tsuccess_count,\r\n\t\t\t\ttotal_failure_count,\r\n\t\t\t\tconnection_failure_count,\r\n\t\t\t\tterminated_connection_count,\r\n\t\t\t\tthrottled_connection_count\r\n\t\t\tFROM\r\n\t\t\t\tsys.database_connection_stats\r\n\t\t\tWHERE\r\n\t\t\t\tstart_time > {0} AND\r\n\t\t\t\tstart_time <= {1}\r\n\t\t\tORDER BY\r\n\t\t\t\tstart_time desc,\r\n\t\t\t\tdatabase_name";

	public const string JobName = "SqlConnectionStatsProvider";

	public override string DisplayName => StringManager.GetString(StringManager.StringId.Title_SqlConnectionStatsProvider);

	public override string Description => StringManager.GetString(StringManager.StringId.Description_SqlConnectionStatsProvider);

	public SqlConnectionStatsProvider()
	{
	}

	public SqlConnectionStatsProvider(SPService service)
		: base("SqlConnectionStatsProvider", service)
	{
	}

	public override void ProcessDataRecord(IDatabaseServerConfiguration server, IDataRecord record)
	{
		SqlConnectionStatsUsageProvider.WriteUsageEntry(server.ServerReferenceId, server.ServerName, record["database_name"] as string, (DateTime)record["start_time"], (DateTime)record["end_time"], (int)record["success_count"], (int)record["total_failure_count"], (int)record["connection_failure_count"], (int)record["terminated_connection_count"], (int)record["throttled_connection_count"]);
	}

	public override SqlString GetCommand(DateTime timeRangeStart, DateTime timeRangeEnd)
	{
		SqlString sqlString = SqlString.Value(timeRangeStart.ToString());
		SqlString sqlString2 = SqlString.Value(timeRangeEnd.ToString());
		return SqlString.Format("\r\n\t\t\tSELECT\r\n\t\t\t\tdatabase_name,\r\n\t\t\t\tstart_time,\r\n\t\t\t\tend_time,\r\n\t\t\t\tsuccess_count,\r\n\t\t\t\ttotal_failure_count,\r\n\t\t\t\tconnection_failure_count,\r\n\t\t\t\tterminated_connection_count,\r\n\t\t\t\tthrottled_connection_count\r\n\t\t\tFROM\r\n\t\t\t\tsys.database_connection_stats\r\n\t\t\tWHERE\r\n\t\t\t\tstart_time > {0} AND\r\n\t\t\t\tstart_time <= {1}\r\n\t\t\tORDER BY\r\n\t\t\t\tstart_time desc,\r\n\t\t\t\tdatabase_name", sqlString, sqlString2);
	}

	public override void UpdatePerfCounters(long startTicks, long rowCount)
	{
		ULS.SendTraceTag(2883714u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SqlConnectionStatsProvider : Updating [PCID.AsDalPlaceHolder2] and [PCID.AsDalPlaceHolder2] to indicate time spent (in mS).");
		PerfmonUtilities.SetDurationMilliseconds(PCID.AsDalPlaceHolder2, PCID.AsDalPlaceHolder1, startTicks);
		ULS.SendTraceTag(2883715u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SqlConnectionStatsProvider : Updating [PCID.AsDalPlaceHolder3] with rowCount.");
		ULS.PerfmonSet(PCID.AsDalPlaceHolder3, rowCount);
	}
}
