using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B8C RID: 2956
	[Guid("78e7a32a-05de-4f39-a4a0-3802b153a7db")]
	internal class SPAverageResourceUtilizationLog : SPContentDatabaseJobDefinition
	{
		// Token: 0x06007D6B RID: 32107 RVA: 0x00395DFC File Offset: 0x00393FFC
		public SPAverageResourceUtilizationLog()
		{
		}

		// Token: 0x06007D6C RID: 32108 RVA: 0x00395E04 File Offset: 0x00394004
		public SPAverageResourceUtilizationLog(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x1700247E RID: 9342
		// (get) Token: 0x06007D6D RID: 32109 RVA: 0x00395E0E File Offset: 0x0039400E
		public override string DisplayName
		{
			get
			{
				return "CollectQDSUtilizationData";
			}
		}

		// Token: 0x1700247F RID: 9343
		// (get) Token: 0x06007D6E RID: 32110 RVA: 0x00395E15 File Offset: 0x00394015
		public override string Description
		{
			get
			{
				return "job to collect average resource utilization per SPROC name";
			}
		}

		// Token: 0x06007D6F RID: 32111 RVA: 0x00395E1C File Offset: 0x0039401C
		public override void Execute(SPJobState jobState)
		{
			this.ExpectedEndTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
			base.Execute(jobState);
		}

		// Token: 0x06007D70 RID: 32112 RVA: 0x00395E44 File Offset: 0x00394044
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			if (jobState.ShouldStop)
			{
				return;
			}
			if (DateTime.Now > this.ExpectedEndTime)
			{
				if (jobState != null)
				{
					jobState.Pause();
				}
				return;
			}
			if (!contentDatabase.IsSqlAzure)
			{
				return;
			}
			this.CollectData(contentDatabase.SqlSession, contentDatabase.Server, contentDatabase.DisplayName);
		}

		// Token: 0x06007D71 RID: 32113 RVA: 0x00395E98 File Offset: 0x00394098
		private void CollectData(SqlSession session, string serverName, string databaseName)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetQuery(SPAverageResourceUtilizationLog.s_ResourceScapingString);
				spsqlCommand.Parameters.AddWithValue("@fromtime", DateTime.UtcNow.AddHours(-1.25));
				try
				{
					using (SqlDataReader sqlDataReader = session.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader != null && sqlDataReader.HasRows)
						{
							while (sqlDataReader.Read())
							{
								AverageResourceUtilizationLog averageResourceUtilizationLog = new AverageResourceUtilizationLog(serverName, databaseName, this.SafeReaderProxy<string>("SPROCName", sqlDataReader), this.SafeReaderProxy<string>("QueryHash", sqlDataReader), this.SafeReaderProxy<string>("SQLQueryText", sqlDataReader), this.SafeReaderProxy<long>("IntervalId", sqlDataReader), this.SafeReaderProxy<long>("PlanId", sqlDataReader), this.SafeReaderProxy<long>("QueryId", sqlDataReader), this.SafeReaderProxy<DateTimeOffset>("QueryStartTime", sqlDataReader).DateTime, this.SafeReaderProxy<DateTimeOffset>("QueryEndTime", sqlDataReader).DateTime, this.SafeReaderProxy<double>("AverageLogBytesUsed", sqlDataReader), this.SafeReaderProxy<double>("AverageNumPhysicalIOReads", sqlDataReader), this.SafeReaderProxy<double>("AverageQueryMaxUsedMemory", sqlDataReader), this.SafeReaderProxy<double>("AverageLogicalIOReads", sqlDataReader), this.SafeReaderProxy<double>("AverageDuration", sqlDataReader), this.SafeReaderProxy<long>("CountofCompiles", sqlDataReader), this.SafeReaderProxy<long>("CountofExecutions", sqlDataReader), this.SafeReaderProxy<double>("AverageCompileDuration", sqlDataReader), this.SafeReaderProxy<double>("AverageCPUUsage", sqlDataReader), this.SafeReaderProxy<double>("AverageLogicalWrites", sqlDataReader), this.SafeReaderProxy<double>("AverageTempDBSpaceUsed", sqlDataReader), this.SafeReaderProxy<double>("AverageRowCount", sqlDataReader));
								averageResourceUtilizationLog.WriteLog();
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23671510U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPAverageResourceUtilizationLog: Error in CollectData method: {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x06007D72 RID: 32114 RVA: 0x003960B4 File Offset: 0x003942B4
		private T SafeReaderProxy<T>(string key, SqlDataReader dr)
		{
			object obj = dr[key];
			if (Convert.IsDBNull(obj))
			{
				return default(T);
			}
			return (T)((object)obj);
		}

		// Token: 0x04004670 RID: 18032
		internal const string DefaultName = "job-collect-qds-utilization";

		// Token: 0x04004671 RID: 18033
		private static string s_ResourceScapingString = "\r\n        DECLARE @dbid int = db_id();\r\n        WITH AverageResourceUtilizationLog AS\r\n        (\r\n            SELECT\r\n            ISNULL(object_name(convert(int, qsq.object_id), @dbid),'Adhoc SQL') as SPROCName,  \t\r\n            qsrs.avg_log_bytes_used,\r\n            qsrs.avg_num_physical_io_reads,\r\n            qsrs.avg_query_max_used_memory,\r\n            qsrs.avg_logical_io_reads,\r\n            qsrs.avg_duration,\r\n            qsrs.avg_cpu_time,\r\n            qsrs.avg_logical_io_writes,\r\n            qsrs.avg_tempdb_space_used,\r\n            qsrs.avg_rowcount,\r\n            qsrs.count_executions,\t\r\n            qsqt.query_sql_text,\r\n            qsqt.query_text_id,\r\n            qsrsi.runtime_stats_interval_id,\r\n            qsrsi.start_time,\r\n            qsrsi.end_time,\r\n            qsp.query_id,\r\n            qsp.plan_id,\r\n            qsq.avg_compile_duration,\r\n            qsq.count_compiles,\r\n            qsq.query_hash\r\n            FROM sys.query_store_runtime_stats qsrs\r\n            Left Outer JOIN sys.query_store_plan qsp\r\n            ON\r\n            qsp.plan_id = qsrs.plan_id\r\n            Left Outer JOIN sys.query_store_query qsq\r\n            ON\r\n            qsq.query_id = qsp.query_id\r\n            Left Outer JOIN sys.query_store_query_text qsqt\r\n            ON\r\n            qsqt.query_text_id = qsq.query_text_id\r\n            Left Outer JOIN sys.query_store_runtime_stats_interval qsrsi\r\n            ON\r\n            qsrsi.runtime_stats_interval_id = qsrs.runtime_stats_interval_id\r\n            WHERE qsrsi.start_time > @fromtime\r\n        )\r\n        SELECT \r\n        SPROCName,\r\n        CAST(REPLACE(query_sql_text, char(9), '') AS varchar(1024)) AS SQLQueryText,\r\n        CONVERT(varchar, query_hash, 1) AS QueryHash,\r\n        runtime_stats_interval_id AS IntervalId,\r\n        plan_id AS PlanId,\r\n        query_id AS QueryId,\r\n        start_time AS QueryStartTime,\r\n        end_time AS QueryEndTime,\r\n        avg_log_bytes_used AS AverageLogBytesUsed,\r\n        avg_num_physical_io_reads AS AverageNumPhysicalIOReads,\r\n        avg_query_max_used_memory AS AverageQueryMaxUsedMemory,\r\n        avg_logical_io_reads AS AverageLogicalIOReads,\r\n        avg_duration AS AverageDuration,\r\n        count_compiles AS CountofCompiles,\r\n        count_executions AS CountofExecutions,\r\n        avg_compile_duration AS AverageCompileDuration,\r\n        avg_cpu_time AS AverageCPUUsage,\r\n        avg_logical_io_writes AS AverageLogicalWrites,\r\n        avg_tempdb_space_used AS AverageTempDBSpaceUsed,\r\n        avg_rowcount AS AverageRowCount\r\n        FROM AverageResourceUtilizationLog\r\n        ";

		// Token: 0x04004672 RID: 18034
		private DateTime ExpectedEndTime;
	}
}
