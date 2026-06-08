using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("78e7a32a-05de-4f39-a4a0-3802b153a7db")]
internal class SPAverageResourceUtilizationLog : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-collect-qds-utilization";

	private static string s_ResourceScapingString = "\r\n        DECLARE @dbid int = db_id();\r\n        WITH AverageResourceUtilizationLog AS\r\n        (\r\n            SELECT\r\n            ISNULL(object_name(convert(int, qsq.object_id), @dbid),'Adhoc SQL') as SPROCName,  \t\r\n            qsrs.avg_log_bytes_used,\r\n            qsrs.avg_num_physical_io_reads,\r\n            qsrs.avg_query_max_used_memory,\r\n            qsrs.avg_logical_io_reads,\r\n            qsrs.avg_duration,\r\n            qsrs.avg_cpu_time,\r\n            qsrs.avg_logical_io_writes,\r\n            qsrs.avg_tempdb_space_used,\r\n            qsrs.avg_rowcount,\r\n            qsrs.count_executions,\t\r\n            qsqt.query_sql_text,\r\n            qsqt.query_text_id,\r\n            qsrsi.runtime_stats_interval_id,\r\n            qsrsi.start_time,\r\n            qsrsi.end_time,\r\n            qsp.query_id,\r\n            qsp.plan_id,\r\n            qsq.avg_compile_duration,\r\n            qsq.count_compiles,\r\n            qsq.query_hash\r\n            FROM sys.query_store_runtime_stats qsrs\r\n            Left Outer JOIN sys.query_store_plan qsp\r\n            ON\r\n            qsp.plan_id = qsrs.plan_id\r\n            Left Outer JOIN sys.query_store_query qsq\r\n            ON\r\n            qsq.query_id = qsp.query_id\r\n            Left Outer JOIN sys.query_store_query_text qsqt\r\n            ON\r\n            qsqt.query_text_id = qsq.query_text_id\r\n            Left Outer JOIN sys.query_store_runtime_stats_interval qsrsi\r\n            ON\r\n            qsrsi.runtime_stats_interval_id = qsrs.runtime_stats_interval_id\r\n            WHERE qsrsi.start_time > @fromtime\r\n        )\r\n        SELECT \r\n        SPROCName,\r\n        CAST(REPLACE(query_sql_text, char(9), '') AS varchar(1024)) AS SQLQueryText,\r\n        CONVERT(varchar, query_hash, 1) AS QueryHash,\r\n        runtime_stats_interval_id AS IntervalId,\r\n        plan_id AS PlanId,\r\n        query_id AS QueryId,\r\n        start_time AS QueryStartTime,\r\n        end_time AS QueryEndTime,\r\n        avg_log_bytes_used AS AverageLogBytesUsed,\r\n        avg_num_physical_io_reads AS AverageNumPhysicalIOReads,\r\n        avg_query_max_used_memory AS AverageQueryMaxUsedMemory,\r\n        avg_logical_io_reads AS AverageLogicalIOReads,\r\n        avg_duration AS AverageDuration,\r\n        count_compiles AS CountofCompiles,\r\n        count_executions AS CountofExecutions,\r\n        avg_compile_duration AS AverageCompileDuration,\r\n        avg_cpu_time AS AverageCPUUsage,\r\n        avg_logical_io_writes AS AverageLogicalWrites,\r\n        avg_tempdb_space_used AS AverageTempDBSpaceUsed,\r\n        avg_rowcount AS AverageRowCount\r\n        FROM AverageResourceUtilizationLog\r\n        ";

	private DateTime ExpectedEndTime;

	public override string DisplayName => "CollectQDSUtilizationData";

	public override string Description => "job to collect average resource utilization per SPROC name";

	public SPAverageResourceUtilizationLog()
	{
	}

	public SPAverageResourceUtilizationLog(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		ExpectedEndTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
		base.Execute(jobState);
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if (!jobState.ShouldStop)
		{
			if (DateTime.Now > ExpectedEndTime)
			{
				jobState?.Pause();
			}
			else if (contentDatabase.IsSqlAzure)
			{
				CollectData(contentDatabase.SqlSession, contentDatabase.Server, contentDatabase.DisplayName);
			}
		}
	}

	private void CollectData(SqlSession session, string serverName, string databaseName)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetQuery(s_ResourceScapingString);
		sPSqlCommand.Parameters.AddWithValue("@fromtime", DateTime.UtcNow.AddHours(-1.25));
		try
		{
			using SqlDataReader sqlDataReader = session.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			if (sqlDataReader != null && sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					AverageResourceUtilizationLog averageResourceUtilizationLog = new AverageResourceUtilizationLog(serverName, databaseName, SafeReaderProxy<string>("SPROCName", sqlDataReader), SafeReaderProxy<string>("QueryHash", sqlDataReader), SafeReaderProxy<string>("SQLQueryText", sqlDataReader), SafeReaderProxy<long>("IntervalId", sqlDataReader), SafeReaderProxy<long>("PlanId", sqlDataReader), SafeReaderProxy<long>("QueryId", sqlDataReader), SafeReaderProxy<DateTimeOffset>("QueryStartTime", sqlDataReader).DateTime, SafeReaderProxy<DateTimeOffset>("QueryEndTime", sqlDataReader).DateTime, SafeReaderProxy<double>("AverageLogBytesUsed", sqlDataReader), SafeReaderProxy<double>("AverageNumPhysicalIOReads", sqlDataReader), SafeReaderProxy<double>("AverageQueryMaxUsedMemory", sqlDataReader), SafeReaderProxy<double>("AverageLogicalIOReads", sqlDataReader), SafeReaderProxy<double>("AverageDuration", sqlDataReader), SafeReaderProxy<long>("CountofCompiles", sqlDataReader), SafeReaderProxy<long>("CountofExecutions", sqlDataReader), SafeReaderProxy<double>("AverageCompileDuration", sqlDataReader), SafeReaderProxy<double>("AverageCPUUsage", sqlDataReader), SafeReaderProxy<double>("AverageLogicalWrites", sqlDataReader), SafeReaderProxy<double>("AverageTempDBSpaceUsed", sqlDataReader), SafeReaderProxy<double>("AverageRowCount", sqlDataReader));
					averageResourceUtilizationLog.WriteLog();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23671510u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPAverageResourceUtilizationLog: Error in CollectData method: {0}", ex);
		}
	}

	private T SafeReaderProxy<T>(string key, SqlDataReader dr)
	{
		object obj = dr[key];
		if (Convert.IsDBNull(obj))
		{
			return default(T);
		}
		return (T)obj;
	}
}
