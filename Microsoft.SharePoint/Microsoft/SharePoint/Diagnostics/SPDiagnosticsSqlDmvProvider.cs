using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019D0 RID: 6608
	[Guid("AFE71158-F2C9-4ecb-AD9E-113FD114F5E7")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDiagnosticsSqlDmvProvider : SPDiagnosticsSqlProvider
	{
		// Token: 0x17005292 RID: 21138
		// (get) Token: 0x06010A6F RID: 68207 RVA: 0x006638C1 File Offset: 0x00661AC1
		// (set) Token: 0x06010A70 RID: 68208 RVA: 0x006638C9 File Offset: 0x00661AC9
		public int AverageWorkerTimeThreshold
		{
			get
			{
				return this.m_AverageWorkerTimeThreshold;
			}
			set
			{
				this.m_AverageWorkerTimeThreshold = value;
			}
		}

		// Token: 0x17005293 RID: 21139
		// (get) Token: 0x06010A71 RID: 68209 RVA: 0x006638D2 File Offset: 0x00661AD2
		// (set) Token: 0x06010A72 RID: 68210 RVA: 0x006638DA File Offset: 0x00661ADA
		public int TotalIOOperationsThreshold
		{
			get
			{
				return this.m_TotalIOOperationsThreshold;
			}
			set
			{
				this.m_TotalIOOperationsThreshold = value;
			}
		}

		// Token: 0x17005294 RID: 21140
		// (get) Token: 0x06010A73 RID: 68211 RVA: 0x006638E3 File Offset: 0x00661AE3
		public override string TableName
		{
			get
			{
				return "SQLDMVQueries";
			}
		}

		// Token: 0x17005295 RID: 21141
		// (get) Token: 0x06010A74 RID: 68212 RVA: 0x006638EA File Offset: 0x00661AEA
		public override bool RunOnAzureSql
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17005296 RID: 21142
		// (get) Token: 0x06010A75 RID: 68213 RVA: 0x006638F0 File Offset: 0x00661AF0
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return new List<SPColumnDefinition>
				{
					new SPColumnDefinition("Last_Execution_Time", SqlDbType.DateTime),
					new SPColumnDefinition("Execution_Count", SqlDbType.BigInt),
					new SPColumnDefinition("Average_IO", SqlDbType.BigInt),
					new SPColumnDefinition("Total_IO", SqlDbType.BigInt),
					new SPColumnDefinition("Logical_Reads", SqlDbType.BigInt),
					new SPColumnDefinition("Logical_Writes", SqlDbType.BigInt),
					new SPColumnDefinition("Average_CPU", SqlDbType.BigInt),
					new SPColumnDefinition("Total_Worker_Time", SqlDbType.BigInt),
					new SPColumnDefinition("Maximum_Worker_Time", SqlDbType.BigInt),
					new SPColumnDefinition("Total_Elapsed_Time", SqlDbType.BigInt),
					new SPColumnDefinition("Last_Worker_Time", SqlDbType.BigInt),
					new SPColumnDefinition("Database_Id", SqlDbType.BigInt),
					new SPColumnDefinition("Database_Name", SqlDbType.NVarChar, -1),
					new SPColumnDefinition("Object_Id", SqlDbType.BigInt),
					new SPColumnDefinition("Object_Name", SqlDbType.NVarChar, -1),
					new SPColumnDefinition("Query_Text", SqlDbType.NVarChar, -1),
					new SPColumnDefinition("Query_Plan", SqlDbType.NVarChar, -1)
				};
			}
		}

		// Token: 0x17005297 RID: 21143
		// (get) Token: 0x06010A76 RID: 68214 RVA: 0x00663A30 File Offset: 0x00661C30
		protected override string Query
		{
			get
			{
				return string.Concat(new string[]
				{
					"\r\nSELECT \r\n    TOP 10\r\n    DATEADD(HOUR, DATEDIFF(HOUR, GetDate(), GetUTCDate()), last_execution_time) AS [Last_Execution_Time],\r\n\tqs.execution_count AS [Execution_Count],    \r\n    (qs.total_logical_reads + qs.total_logical_writes) / qs.execution_count AS [Average_IO],\r\n\t(qs.total_logical_reads + qs.total_logical_writes) AS [Total_IO],\r\n    qs.total_logical_reads AS [Logical_Reads],\r\n    qs.total_logical_writes AS [Logical_Writes],\r\n    (qs.total_worker_time) / 1000 / qs.execution_count AS [Average_CPU],\r\n    total_worker_time / 1000 AS [Total_Worker_Time],\r\n    max_worker_time / 1000 AS [Maximum_Worker_Time],\r\n    total_elapsed_time / 1000 AS [Total_Elapsed_Time],\r\n    last_worker_time / 1000 AS [Last_Worker_Time],    \r\n    qt.dbid AS [Database_Id],\r\n    db_name(qt.dbid) AS [Database_Name],\r\n    qt.objectid AS [Object_Id],\r\n    object_name(qt.objectid, qt.dbid) AS [Object_Name],\r\n    SUBSTRING(qt.text,\r\n        qs.statement_start_offset/2,\r\n        (CASE WHEN\r\n            qs.statement_end_offset = -1 \r\n             THEN\r\n            len(convert(nvarchar(max),\r\n            qt.text)) * 2 \r\n             ELSE\r\n            qs.statement_end_offset\r\n        END\r\n        -qs.statement_start_offset)/2) \r\n    AS [Query_Text],\r\n    qp.query_plan AS [Query_Plan]\r\nFROM \r\n    sys.dm_exec_query_stats qs\r\n    CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) AS qt\r\n    CROSS APPLY sys.dm_exec_query_plan(qs.plan_handle) AS qp\r\nWHERE\r\n    ((qs.total_logical_reads + qs.total_logical_writes) > ",
					this.TotalIOOperationsThreshold.ToString(NumberFormatInfo.InvariantInfo),
					" OR (qs.total_worker_time / qs.execution_count ) > ",
					(1000 * this.AverageWorkerTimeThreshold).ToString(NumberFormatInfo.InvariantInfo),
					") AND last_execution_time > @LastExecutionTime\r\nORDER BY [Average_IO] DESC"
				});
			}
		}

		// Token: 0x17005298 RID: 21144
		// (get) Token: 0x06010A77 RID: 68215 RVA: 0x00663A94 File Offset: 0x00661C94
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPDiagnosticsSqlDMVProviderDescription", new object[0]);
			}
		}

		// Token: 0x06010A78 RID: 68216 RVA: 0x00663AA6 File Offset: 0x00661CA6
		public SPDiagnosticsSqlDmvProvider()
		{
		}

		// Token: 0x06010A79 RID: 68217 RVA: 0x00663AC4 File Offset: 0x00661CC4
		public SPDiagnosticsSqlDmvProvider(SPService service)
			: base(SPResource.GetString("SPDiagnosticsSqlDMVProviderTitle", new object[0]), "job-diagnostics-sql-dmv-provider", "every 30 minutes", service)
		{
		}

		// Token: 0x0400AA77 RID: 43639
		[Persisted]
		private int m_AverageWorkerTimeThreshold = 500;

		// Token: 0x0400AA78 RID: 43640
		[Persisted]
		private int m_TotalIOOperationsThreshold = 100000;
	}
}
