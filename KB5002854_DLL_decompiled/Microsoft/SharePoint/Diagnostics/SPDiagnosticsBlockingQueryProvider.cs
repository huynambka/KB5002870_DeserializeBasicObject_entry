using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics;

[Guid("30BC3359-B628-4be8-AD2B-05F043642C7C")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDiagnosticsBlockingQueryProvider : SPDiagnosticsSqlProvider
{
	[Persisted]
	private int m_WaitTimeThreshold = 500;

	public int WaitTimeThreshold
	{
		get
		{
			return m_WaitTimeThreshold;
		}
		set
		{
			m_WaitTimeThreshold = value;
		}
	}

	public override string TableName => "BlockingQueries";

	public override bool RunOnAzureSql => true;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			List<SPColumnDefinition> list = new List<SPColumnDefinition>();
			list.Add(new SPColumnDefinition("BlockedModule", SqlDbType.NVarChar, 776));
			list.Add(new SPColumnDefinition("BlockedStatement", SqlDbType.NVarChar, -1));
			list.Add(new SPColumnDefinition("BlockingModule", SqlDbType.NVarChar, 776));
			list.Add(new SPColumnDefinition("BlockingStatement", SqlDbType.NVarChar, -1));
			list.Add(new SPColumnDefinition("Wait_Type", SqlDbType.NVarChar, 60));
			list.Add(new SPColumnDefinition("Total_Wait_Time_MS", SqlDbType.BigInt));
			list.Add(new SPColumnDefinition("Sessions_Waiting_Count", SqlDbType.Int));
			list.Add(new SPColumnDefinition("Waiting_Session_Name", SqlDbType.NVarChar, 255));
			list.Add(new SPColumnDefinition("Blocking_Session_Name", SqlDbType.NVarChar, 255));
			list.Add(new SPColumnDefinition("Waiting_Host_Name", SqlDbType.NVarChar, 60));
			list.Add(new SPColumnDefinition("Blocking_Host_Name", SqlDbType.NVarChar, 60));
			list.Add(new SPColumnDefinition("Blocking_Wait_Type", SqlDbType.NVarChar, 60));
			return list;
		}
	}

	protected override string Query => "\r\nwith Statements ([Blocked module], [Blocked statement start], [Blocked statement end],\r\n                 [Blocking module], [Blocking statement start], [Blocking statement end],\r\n                 [Wait type], [Total wait time (MS)], [Wait Session Name],[Blocking Session Name],[Wait HostName],[Blocking HostName],[Blocking Wait Type],[Sessions waiting (count)])\r\nas\r\n(\r\n  select BlockedR.sql_handle as [Blocked Module],\r\n         BlockedR.statement_start_offset as [Blocked Statement start],\r\n         BlockedR.statement_end_offset as [Blocked Statement end],\r\n         coalesce(BlockingR.sql_handle,BlockingC.most_recent_sql_handle) as [Blocking Module],\r\n         coalesce(BlockingR.statement_start_offset,0) as [Blocking statement start],\r\n         coalesce(BlockingR.statement_end_offset,-1) as [Blocking statement end],\r\n         BlockedR.wait_type as [Wait type],\r\n         sum(convert(bigint, BlockedR.wait_time)) as [Total wait time (MS)],\r\n         BlockedS.program_name as [Wait Session Name],\r\n         BlockingS.program_name as [Blocking Session Name],\r\n         BlockedS.host_name as [Wait HostName],\r\n         BlockingS.host_name as [Blocking HostName],\r\n         BlockingR.wait_type as [Blocking Wait Type],\r\n         count(1) as [Sessions waiting (count)]\r\n  from  sys.dm_exec_requests as BlockedR \r\n       left outer join sys.dm_exec_requests as BlockingR on BlockingR.session_id = BlockedR.blocking_session_id\r\n       left outer join sys.dm_exec_sessions as BlockedS on BlockedR.session_id=BlockedS.session_id\r\n       left outer join sys.dm_exec_sessions as BlockingS on BlockedR.blocking_session_id=BlockingS.session_id\r\n       left outer join sys.dm_exec_connections as BlockingC on BlockedR.blocking_session_id=BlockingC.most_recent_session_id\r\n  where BlockedR.Wait_time > " + WaitTimeThreshold + "\r\n  group by BlockedR.sql_handle, BlockedR.statement_start_offset, BlockedR.statement_end_offset,\r\n           coalesce(BlockingR.sql_handle,BlockingC.most_recent_sql_handle), coalesce(BlockingR.statement_start_offset,0), coalesce(BlockingR.statement_end_offset,-1),\r\n           BlockedR.wait_type,BlockedS.program_name, BlockingS.program_name,BlockedS.host_name,BlockingS.host_name,BlockingR.wait_type\r\n)\r\nselect coalesce(quotename(db_name(BlockedText.dbid)), N'-') + N'.' + coalesce(quotename(object_schema_name(BlockedText.objectid, BlockedText.dbid)), N'-') + N'.' + coalesce(quotename(object_name(BlockedText.objectid, BlockedText.dbid)), N'-') as [Blocked module],\r\n       coalesce(substring(BlockedText.text,\r\n                          (S.[Blocked statement start]/2) + 1,\r\n                          ((case S.[Blocked statement end] \r\n                              when -1 then datalength(BlockedText.text)\r\n                              else S.[Blocked statement end]\r\n                            end \r\n                            - S.[Blocked statement start])/2) + 1), N'') as [Blocked statement],\r\n       coalesce(quotename(db_name(BlockingText.dbid)), N'-') + N'.' + coalesce(quotename(object_schema_name(BlockingText.objectid, BlockingText.dbid)), N'-') + N'.' + coalesce(quotename(object_name(BlockingText.objectid, BlockingText.dbid)), N'-') as [Blocking module],\r\n       coalesce(substring(BlockingText.text,\r\n                          (S.[Blocking statement start]/2) + 1,\r\n                          ((case S.[Blocking statement end] \r\n                              when -1 then datalength(BlockingText.text)\r\n                              else S.[Blocking statement end]\r\n                            end \r\n                            - S.[Blocking statement start])/2) + 1), N'') as [Blocking statement],\r\n       S.[Wait type] as [Wait type],\r\n       S.[Total wait time (MS)] as [Total wait time (MS)],\r\n       S.[Sessions waiting (count)] as [Sessions waiting (count)],\r\n       S.[Wait Session Name],\r\n       S.[Blocking Session Name],\r\n       S.[Wait HostName],\r\n       S.[Blocking HostName],\r\n       S.[Blocking Wait Type]\r\nfrom Statements as S\r\n     cross apply sys.dm_exec_sql_text(S.[Blocked module]) as BlockedText\r\n     cross apply sys.dm_exec_sql_text(S.[Blocking module]) as BlockingText\r\norder by S.[Total wait time (MS)] desc \r\noption (force order);";

	public override string Description => SPResource.GetString("SPDiagnosticsBlockedQueryProviderDescription");

	public SPDiagnosticsBlockingQueryProvider()
	{
	}

	public SPDiagnosticsBlockingQueryProvider(SPService service)
		: base(SPResource.GetString("SPDiagnosticsBlockedQueryProviderTitle"), "job-diagnostics-blocking-query-provider", "every 15 seconds", service)
	{
		base.IsDisabled = false;
	}
}
