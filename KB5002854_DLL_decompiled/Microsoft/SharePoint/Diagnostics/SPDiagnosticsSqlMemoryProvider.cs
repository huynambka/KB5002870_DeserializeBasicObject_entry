using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[Guid("E2681113-C3A5-4c69-B982-96FD96566DFC")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDiagnosticsSqlMemoryProvider : SPDiagnosticsSqlProvider
{
	public override string TableName => "SQLMemoryQueries";

	public override bool RunOnAzureSql => true;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			List<SPColumnDefinition> list = new List<SPColumnDefinition>();
			list.Add(new SPColumnDefinition("Last_Execution_Time", SqlDbType.DateTime));
			list.Add(new SPColumnDefinition("Grant_Time", SqlDbType.DateTime));
			list.Add(new SPColumnDefinition("Requested_Memory", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Granted_Memory", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Required_Memory", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Used_Memory", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Max_Used_Memory", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("DOP", SqlDbType.SmallInt));
			list.Add(new SPColumnDefinition("Query_Cost", SqlDbType.Float));
			list.Add(new SPColumnDefinition("Wait_Time", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Database_Id", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Database_Name", SqlDbType.NVarChar, -1));
			list.Add(new SPColumnDefinition("Object_Id", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Object_Name", SqlDbType.NVarChar, -1));
			list.Add(new SPColumnDefinition("Query_Text", SqlDbType.NVarChar, -1));
			list.Add(new SPColumnDefinition("Query_Plan", SqlDbType.NVarChar, -1));
			return list;
		}
	}

	protected override string Query => "\r\nSELECT \r\n    DATEADD(HOUR, DATEDIFF(HOUR, GetDate(), GetUTCDate()), request_time) AS [Last_Execution_Time],\r\n    DATEADD(HOUR, DATEDIFF(HOUR, GetDate(), GetUTCDate()), grant_time) AS [Grant_Time],\r\n    qs.requested_memory_kb AS [Requested_Memory],\r\n    qs.granted_memory_kb AS [Granted_Memory],\r\n    qs.required_memory_kb AS [Required_Memory],\r\n    qs.used_memory_kb AS [Used_Memory],\r\n    qs.max_used_memory_kb AS [Max_Used_Memory],\r\n    qs.dop AS [DOP],\r\n    qs.query_cost AS [Query_Cost],\r\n    qs.wait_time_ms as [Wait_Time],\r\n    qt.dbid AS [Database_Id],\r\n    db_name(qt.dbid) AS [Database_Name],\r\n    qt.objectid AS [Object_Id],\r\n    object_name(qt.objectid, qt.dbid) AS [Object_Name],\r\n    qt.text AS [Query_Text],\r\n    qp.query_plan AS [Query_Plan]\r\nFROM \r\n    sys.dm_exec_query_memory_grants qs\r\n    CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) AS qt\r\n    CROSS APPLY sys.dm_exec_query_plan(qs.plan_handle) AS qp\r\nWHERE\r\n    qs.request_time > @LastExecutionTime AND\r\n    qs.requested_memory_kb > 2048";

	public override string Description => SPResource.GetString("SPDiagnosticsSqlDMVProviderDescription");

	public SPDiagnosticsSqlMemoryProvider()
	{
	}

	public SPDiagnosticsSqlMemoryProvider(SPService service)
		: base(SPResource.GetString("SPDiagnosticsSqlMemoryProviderTitle"), "job-diagnostics-sql-memory-provider", "every 15 seconds", service)
	{
		base.Flags |= 8;
	}
}
