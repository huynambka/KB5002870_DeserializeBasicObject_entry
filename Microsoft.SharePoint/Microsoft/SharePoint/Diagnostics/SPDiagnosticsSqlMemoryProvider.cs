using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020019D1 RID: 6609
	[Guid("E2681113-C3A5-4c69-B982-96FD96566DFC")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDiagnosticsSqlMemoryProvider : SPDiagnosticsSqlProvider
	{
		// Token: 0x17005299 RID: 21145
		// (get) Token: 0x06010A7A RID: 68218 RVA: 0x00663AFD File Offset: 0x00661CFD
		public override string TableName
		{
			get
			{
				return "SQLMemoryQueries";
			}
		}

		// Token: 0x1700529A RID: 21146
		// (get) Token: 0x06010A7B RID: 68219 RVA: 0x00663B04 File Offset: 0x00661D04
		public override bool RunOnAzureSql
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700529B RID: 21147
		// (get) Token: 0x06010A7C RID: 68220 RVA: 0x00663B08 File Offset: 0x00661D08
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return new List<SPColumnDefinition>
				{
					new SPColumnDefinition("Last_Execution_Time", SqlDbType.DateTime),
					new SPColumnDefinition("Grant_Time", SqlDbType.DateTime),
					new SPColumnDefinition("Requested_Memory", SqlDbType.BigInt),
					new SPColumnDefinition("Granted_Memory", SqlDbType.BigInt),
					new SPColumnDefinition("Required_Memory", SqlDbType.BigInt),
					new SPColumnDefinition("Used_Memory", SqlDbType.BigInt),
					new SPColumnDefinition("Max_Used_Memory", SqlDbType.BigInt),
					new SPColumnDefinition("DOP", SqlDbType.SmallInt),
					new SPColumnDefinition("Query_Cost", SqlDbType.Float),
					new SPColumnDefinition("Wait_Time", SqlDbType.BigInt),
					new SPColumnDefinition("Database_Id", SqlDbType.BigInt),
					new SPColumnDefinition("Database_Name", SqlDbType.NVarChar, -1),
					new SPColumnDefinition("Object_Id", SqlDbType.BigInt),
					new SPColumnDefinition("Object_Name", SqlDbType.NVarChar, -1),
					new SPColumnDefinition("Query_Text", SqlDbType.NVarChar, -1),
					new SPColumnDefinition("Query_Plan", SqlDbType.NVarChar, -1)
				};
			}
		}

		// Token: 0x1700529C RID: 21148
		// (get) Token: 0x06010A7D RID: 68221 RVA: 0x00663C35 File Offset: 0x00661E35
		protected override string Query
		{
			get
			{
				return "\r\nSELECT \r\n    DATEADD(HOUR, DATEDIFF(HOUR, GetDate(), GetUTCDate()), request_time) AS [Last_Execution_Time],\r\n    DATEADD(HOUR, DATEDIFF(HOUR, GetDate(), GetUTCDate()), grant_time) AS [Grant_Time],\r\n    qs.requested_memory_kb AS [Requested_Memory],\r\n    qs.granted_memory_kb AS [Granted_Memory],\r\n    qs.required_memory_kb AS [Required_Memory],\r\n    qs.used_memory_kb AS [Used_Memory],\r\n    qs.max_used_memory_kb AS [Max_Used_Memory],\r\n    qs.dop AS [DOP],\r\n    qs.query_cost AS [Query_Cost],\r\n    qs.wait_time_ms as [Wait_Time],\r\n    qt.dbid AS [Database_Id],\r\n    db_name(qt.dbid) AS [Database_Name],\r\n    qt.objectid AS [Object_Id],\r\n    object_name(qt.objectid, qt.dbid) AS [Object_Name],\r\n    qt.text AS [Query_Text],\r\n    qp.query_plan AS [Query_Plan]\r\nFROM \r\n    sys.dm_exec_query_memory_grants qs\r\n    CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) AS qt\r\n    CROSS APPLY sys.dm_exec_query_plan(qs.plan_handle) AS qp\r\nWHERE\r\n    qs.request_time > @LastExecutionTime AND\r\n    qs.requested_memory_kb > 2048";
			}
		}

		// Token: 0x1700529D RID: 21149
		// (get) Token: 0x06010A7E RID: 68222 RVA: 0x00663C3C File Offset: 0x00661E3C
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPDiagnosticsSqlDMVProviderDescription", new object[0]);
			}
		}

		// Token: 0x06010A7F RID: 68223 RVA: 0x00663C4E File Offset: 0x00661E4E
		public SPDiagnosticsSqlMemoryProvider()
		{
		}

		// Token: 0x06010A80 RID: 68224 RVA: 0x00663C56 File Offset: 0x00661E56
		public SPDiagnosticsSqlMemoryProvider(SPService service)
			: base(SPResource.GetString("SPDiagnosticsSqlMemoryProviderTitle", new object[0]), "job-diagnostics-sql-memory-provider", "every 15 seconds", service)
		{
			base.Flags |= 8;
		}
	}
}
