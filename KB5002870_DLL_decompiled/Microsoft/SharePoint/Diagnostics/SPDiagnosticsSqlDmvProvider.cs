using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[Guid("AFE71158-F2C9-4ecb-AD9E-113FD114F5E7")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDiagnosticsSqlDmvProvider : SPDiagnosticsSqlProvider
{
	[Persisted]
	private int m_AverageWorkerTimeThreshold = 500;

	[Persisted]
	private int m_TotalIOOperationsThreshold = 100000;

	public int AverageWorkerTimeThreshold
	{
		get
		{
			return m_AverageWorkerTimeThreshold;
		}
		set
		{
			m_AverageWorkerTimeThreshold = value;
		}
	}

	public int TotalIOOperationsThreshold
	{
		get
		{
			return m_TotalIOOperationsThreshold;
		}
		set
		{
			m_TotalIOOperationsThreshold = value;
		}
	}

	public override string TableName => "SQLDMVQueries";

	public override bool RunOnAzureSql => true;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			List<SPColumnDefinition> list = new List<SPColumnDefinition>();
			list.Add(new SPColumnDefinition("Last_Execution_Time", SqlDbType.DateTime));
			list.Add(new SPColumnDefinition("Execution_Count", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Average_IO", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Total_IO", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Logical_Reads", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Logical_Writes", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Average_CPU", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Total_Worker_Time", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Maximum_Worker_Time", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Total_Elapsed_Time", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Last_Worker_Time", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Database_Id", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Database_Name", SqlDbType.NVarChar, -1));
			list.Add(new SPColumnDefinition("Object_Id", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Object_Name", SqlDbType.NVarChar, -1));
			list.Add(new SPColumnDefinition("Query_Text", SqlDbType.NVarChar, -1));
			list.Add(new SPColumnDefinition("Query_Plan", SqlDbType.NVarChar, -1));
			return list;
		}
	}

	protected override string Query => "\r\nSELECT \r\n    TOP 10\r\n    DATEADD(HOUR, DATEDIFF(HOUR, GetDate(), GetUTCDate()), last_execution_time) AS [Last_Execution_Time],\r\n\tqs.execution_count AS [Execution_Count],    \r\n    (qs.total_logical_reads + qs.total_logical_writes) / qs.execution_count AS [Average_IO],\r\n\t(qs.total_logical_reads + qs.total_logical_writes) AS [Total_IO],\r\n    qs.total_logical_reads AS [Logical_Reads],\r\n    qs.total_logical_writes AS [Logical_Writes],\r\n    (qs.total_worker_time) / 1000 / qs.execution_count AS [Average_CPU],\r\n    total_worker_time / 1000 AS [Total_Worker_Time],\r\n    max_worker_time / 1000 AS [Maximum_Worker_Time],\r\n    total_elapsed_time / 1000 AS [Total_Elapsed_Time],\r\n    last_worker_time / 1000 AS [Last_Worker_Time],    \r\n    qt.dbid AS [Database_Id],\r\n    db_name(qt.dbid) AS [Database_Name],\r\n    qt.objectid AS [Object_Id],\r\n    object_name(qt.objectid, qt.dbid) AS [Object_Name],\r\n    SUBSTRING(qt.text,\r\n        qs.statement_start_offset/2,\r\n        (CASE WHEN\r\n            qs.statement_end_offset = -1 \r\n             THEN\r\n            len(convert(nvarchar(max),\r\n            qt.text)) * 2 \r\n             ELSE\r\n            qs.statement_end_offset\r\n        END\r\n        -qs.statement_start_offset)/2) \r\n    AS [Query_Text],\r\n    qp.query_plan AS [Query_Plan]\r\nFROM \r\n    sys.dm_exec_query_stats qs\r\n    CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) AS qt\r\n    CROSS APPLY sys.dm_exec_query_plan(qs.plan_handle) AS qp\r\nWHERE\r\n    ((qs.total_logical_reads + qs.total_logical_writes) > " + TotalIOOperationsThreshold.ToString(NumberFormatInfo.InvariantInfo) + " OR (qs.total_worker_time / qs.execution_count ) > " + (1000 * AverageWorkerTimeThreshold).ToString(NumberFormatInfo.InvariantInfo) + ") AND last_execution_time > @LastExecutionTime\r\nORDER BY [Average_IO] DESC";

	public override string Description => SPResource.GetString("SPDiagnosticsSqlDMVProviderDescription");

	public SPDiagnosticsSqlDmvProvider()
	{
	}

	public SPDiagnosticsSqlDmvProvider(SPService service)
		: base(SPResource.GetString("SPDiagnosticsSqlDMVProviderTitle"), "job-diagnostics-sql-dmv-provider", "every 30 minutes", service)
	{
	}
}
