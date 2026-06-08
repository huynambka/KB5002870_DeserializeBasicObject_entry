using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Usage;

[Guid("3f73e863-7579-4d78-95fe-0cef692609ea")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDatabaseWaitStatisticsJobDefinition : SPJobDefinition
{
	public const string DefaultName = "job-usage-database-wait-statistics";

	private const string query = "\r\nset nocount on;\r\n\r\nif object_id(N'tempdb..[#Results]') is not null\r\nbegin\r\n  drop table [#Results];\r\nend;\r\n\r\ncreate table [#Results]\r\n(\r\n  [Id]                     int identity not null\r\n                             primary key,\r\n  [Type]                   nvarchar(150) not null,\r\n  [Waits (count)]          bigint not null,\r\n  [Total wait time (ms)]   bigint not null,\r\n  [Maximum wait time (ms)] bigint not null,\r\n  [Signal wait time (ms)]  bigint not null,\r\n  [Data Period (ms)]       bigint not null,\r\n  [Server]                 nvarchar(128) not null\r\n);\r\n\r\nbegin try\r\n  declare @serverName nvarchar(128) = convert(nvarchar(128), serverproperty('MachineName'));\r\n\r\n  declare @dataPeriodMs int = (select wait_time_ms                                     -- This lock mostly waits so it can serve as an \r\n                               from sys.dm_os_wait_stats                               -- approximation to how long it has been since\r\n                               where wait_type = N'SQLTRACE_INCREMENTAL_FLUSH_SLEEP'); -- wait and latch statistics were last cleared.\r\n\r\n  insert into #Results ([Type],\r\n                        [Waits (count)], [Total wait time (ms)], [Maximum wait time (ms)], [Signal wait time (ms)],\r\n                        [Data Period (ms)],\r\n                        [Server])\r\n  select N'Lock: ' + WS.wait_type as [Type],\r\n         WS.waiting_tasks_count as [Waits (count)],\r\n         WS.wait_time_ms as [Total wait time (ms)],\r\n         WS.max_wait_time_ms as [Maximum wait time (ms)],\r\n         WS.signal_wait_time_ms as [Signal wait time (ms)],\r\n         @dataPeriodMs as [Data Period (ms)],\r\n         @serverName as [Server]\r\n  from sys.dm_os_wait_stats as WS\r\n  where WS.waiting_tasks_count > 0 -- There will always be a wait for a time period thus it is safe to ignore unused waits and leave as an implied 0 [Waits (count)].\r\n  union all\r\n  select N'Latch: ' + LS.latch_class,\r\n         LS.waiting_requests_count as [Waits (count)],\r\n         LS.wait_time_ms as [Total wait time (ms)],\r\n         LS.max_wait_time_ms as [Maximum wait time (ms)],\r\n         0 as [Signal wait time (ms)],\r\n         @dataPeriodMs as [Data Period (ms)],\r\n         @serverName as [Server]\r\n  from sys.dm_os_latch_stats as LS\r\n  where LS.waiting_requests_count > 0;  -- There will always be a wait for a time period thus it is safe to ignore unused waits and leave as an implied 0 [Waits (count)].\r\n\r\n  -- Reset the wait statistics.\r\n  dbcc sqlperf ('sys.dm_os_wait_stats', clear) with no_infomsgs;\r\n  dbcc sqlperf ('sys.dm_os_latch_stats', clear) with no_infomsgs;\r\n\r\nend try\r\nbegin catch\r\n-- Mystery error skip database\r\nend catch;\r\n\r\nselect R.[Type],\r\n       R.[Waits (count)], R.[Total wait time (ms)], R.[Maximum wait time (ms)], R.[Signal wait time (ms)],\r\n       R.[Data Period (ms)],\r\n       R.[Server]\r\nfrom [#Results] as R\r\norder by R.[Type];\r\n";

	public override string DisplayName => SPResource.GetString("SPDatabaseWaitStatisticsJobDefinitionDisplayName");

	public override string Description => SPResource.GetString("SPDatabaseWaitStatisticsJobDefinitionDescription");

	public SPDatabaseWaitStatisticsJobDefinition()
	{
	}

	public SPDatabaseWaitStatisticsJobDefinition(SPTimerService service)
		: base("job-usage-database-wait-statistics", service, null, SPJobLockType.Job)
	{
		base.Schedule = new SPHourlySchedule
		{
			BeginMinute = 0,
			EndMinute = 59
		};
	}

	public override void Execute(Guid targetInstanceId)
	{
		foreach (SPDatabaseServiceInstance instance in base.Farm.Services.GetValue<SPDatabaseService>().Instances)
		{
			if (!instance.Server.IsSqlAzure)
			{
				ULS.SendTraceTag(5572131u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.VerboseEx, "SPDatabaseWaitStatisticsJobDefinition: Collect wait statistics for {0}", instance.NormalizedDataSource);
				try
				{
					CollectWaitStatistics(instance.GetMasterSession());
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5572160u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "SPDatabaseWaitStatisticsJobDefinition: Collect wait statistics for {0} failed with {1}.", instance.NormalizedDataSource, ex.Message);
				}
			}
		}
	}

	private void CollectWaitStatistics(SqlSession session)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetQuery("\r\nset nocount on;\r\n\r\nif object_id(N'tempdb..[#Results]') is not null\r\nbegin\r\n  drop table [#Results];\r\nend;\r\n\r\ncreate table [#Results]\r\n(\r\n  [Id]                     int identity not null\r\n                             primary key,\r\n  [Type]                   nvarchar(150) not null,\r\n  [Waits (count)]          bigint not null,\r\n  [Total wait time (ms)]   bigint not null,\r\n  [Maximum wait time (ms)] bigint not null,\r\n  [Signal wait time (ms)]  bigint not null,\r\n  [Data Period (ms)]       bigint not null,\r\n  [Server]                 nvarchar(128) not null\r\n);\r\n\r\nbegin try\r\n  declare @serverName nvarchar(128) = convert(nvarchar(128), serverproperty('MachineName'));\r\n\r\n  declare @dataPeriodMs int = (select wait_time_ms                                     -- This lock mostly waits so it can serve as an \r\n                               from sys.dm_os_wait_stats                               -- approximation to how long it has been since\r\n                               where wait_type = N'SQLTRACE_INCREMENTAL_FLUSH_SLEEP'); -- wait and latch statistics were last cleared.\r\n\r\n  insert into #Results ([Type],\r\n                        [Waits (count)], [Total wait time (ms)], [Maximum wait time (ms)], [Signal wait time (ms)],\r\n                        [Data Period (ms)],\r\n                        [Server])\r\n  select N'Lock: ' + WS.wait_type as [Type],\r\n         WS.waiting_tasks_count as [Waits (count)],\r\n         WS.wait_time_ms as [Total wait time (ms)],\r\n         WS.max_wait_time_ms as [Maximum wait time (ms)],\r\n         WS.signal_wait_time_ms as [Signal wait time (ms)],\r\n         @dataPeriodMs as [Data Period (ms)],\r\n         @serverName as [Server]\r\n  from sys.dm_os_wait_stats as WS\r\n  where WS.waiting_tasks_count > 0 -- There will always be a wait for a time period thus it is safe to ignore unused waits and leave as an implied 0 [Waits (count)].\r\n  union all\r\n  select N'Latch: ' + LS.latch_class,\r\n         LS.waiting_requests_count as [Waits (count)],\r\n         LS.wait_time_ms as [Total wait time (ms)],\r\n         LS.max_wait_time_ms as [Maximum wait time (ms)],\r\n         0 as [Signal wait time (ms)],\r\n         @dataPeriodMs as [Data Period (ms)],\r\n         @serverName as [Server]\r\n  from sys.dm_os_latch_stats as LS\r\n  where LS.waiting_requests_count > 0;  -- There will always be a wait for a time period thus it is safe to ignore unused waits and leave as an implied 0 [Waits (count)].\r\n\r\n  -- Reset the wait statistics.\r\n  dbcc sqlperf ('sys.dm_os_wait_stats', clear) with no_infomsgs;\r\n  dbcc sqlperf ('sys.dm_os_latch_stats', clear) with no_infomsgs;\r\n\r\nend try\r\nbegin catch\r\n-- Mystery error skip database\r\nend catch;\r\n\r\nselect R.[Type],\r\n       R.[Waits (count)], R.[Total wait time (ms)], R.[Maximum wait time (ms)], R.[Signal wait time (ms)],\r\n       R.[Data Period (ms)],\r\n       R.[Server]\r\nfrom [#Results] as R\r\norder by R.[Type];\r\n");
		using SqlDataReader sqlDataReader = session.ExecuteReader(sPSqlCommand, CommandBehavior.SingleResult | CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection);
		while (sqlDataReader.Read())
		{
			int num = 0;
			string waitType = sqlDataReader.GetString(num++);
			long @int = sqlDataReader.GetInt64(num++);
			long int2 = sqlDataReader.GetInt64(num++);
			long int3 = sqlDataReader.GetInt64(num++);
			long int4 = sqlDataReader.GetInt64(num++);
			long int5 = sqlDataReader.GetInt64(num++);
			string databaseServer = sqlDataReader.GetString(num++);
			SPDatabaseWaitStatisticsProvider.LogWaitStatistic(waitType, @int, int2, int3, int4, int5, databaseServer);
		}
	}
}
