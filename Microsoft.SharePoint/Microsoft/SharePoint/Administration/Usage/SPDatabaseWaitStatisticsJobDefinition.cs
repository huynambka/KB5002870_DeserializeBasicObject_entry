using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Usage
{
	// Token: 0x02000BBB RID: 3003
	[Guid("3f73e863-7579-4d78-95fe-0cef692609ea")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPDatabaseWaitStatisticsJobDefinition : SPJobDefinition
	{
		// Token: 0x1700250D RID: 9485
		// (get) Token: 0x06007F19 RID: 32537 RVA: 0x0039D4EC File Offset: 0x0039B6EC
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPDatabaseWaitStatisticsJobDefinitionDisplayName", new object[0]);
			}
		}

		// Token: 0x1700250E RID: 9486
		// (get) Token: 0x06007F1A RID: 32538 RVA: 0x0039D4FE File Offset: 0x0039B6FE
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPDatabaseWaitStatisticsJobDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x06007F1B RID: 32539 RVA: 0x0039D510 File Offset: 0x0039B710
		public SPDatabaseWaitStatisticsJobDefinition()
		{
		}

		// Token: 0x06007F1C RID: 32540 RVA: 0x0039D518 File Offset: 0x0039B718
		public SPDatabaseWaitStatisticsJobDefinition(SPTimerService service)
			: base("job-usage-database-wait-statistics", service, null, SPJobLockType.Job)
		{
			base.Schedule = new SPHourlySchedule
			{
				BeginMinute = 0,
				EndMinute = 59
			};
		}

		// Token: 0x06007F1D RID: 32541 RVA: 0x0039D550 File Offset: 0x0039B750
		public override void Execute(Guid targetInstanceId)
		{
			foreach (SPServiceInstance spserviceInstance in base.Farm.Services.GetValue<SPDatabaseService>().Instances)
			{
				SPDatabaseServiceInstance spdatabaseServiceInstance = (SPDatabaseServiceInstance)spserviceInstance;
				if (!spdatabaseServiceInstance.Server.IsSqlAzure)
				{
					ULS.SendTraceTag(5572131U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.VerboseEx, "SPDatabaseWaitStatisticsJobDefinition: Collect wait statistics for {0}", new object[] { spdatabaseServiceInstance.NormalizedDataSource });
					try
					{
						this.CollectWaitStatistics(spdatabaseServiceInstance.GetMasterSession(true));
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(5572160U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "SPDatabaseWaitStatisticsJobDefinition: Collect wait statistics for {0} failed with {1}.", new object[] { spdatabaseServiceInstance.NormalizedDataSource, ex.Message });
					}
				}
			}
		}

		// Token: 0x06007F1E RID: 32542 RVA: 0x0039D63C File Offset: 0x0039B83C
		private void CollectWaitStatistics(SqlSession session)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetQuery("\r\nset nocount on;\r\n\r\nif object_id(N'tempdb..[#Results]') is not null\r\nbegin\r\n  drop table [#Results];\r\nend;\r\n\r\ncreate table [#Results]\r\n(\r\n  [Id]                     int identity not null\r\n                             primary key,\r\n  [Type]                   nvarchar(150) not null,\r\n  [Waits (count)]          bigint not null,\r\n  [Total wait time (ms)]   bigint not null,\r\n  [Maximum wait time (ms)] bigint not null,\r\n  [Signal wait time (ms)]  bigint not null,\r\n  [Data Period (ms)]       bigint not null,\r\n  [Server]                 nvarchar(128) not null\r\n);\r\n\r\nbegin try\r\n  declare @serverName nvarchar(128) = convert(nvarchar(128), serverproperty('MachineName'));\r\n\r\n  declare @dataPeriodMs int = (select wait_time_ms                                     -- This lock mostly waits so it can serve as an \r\n                               from sys.dm_os_wait_stats                               -- approximation to how long it has been since\r\n                               where wait_type = N'SQLTRACE_INCREMENTAL_FLUSH_SLEEP'); -- wait and latch statistics were last cleared.\r\n\r\n  insert into #Results ([Type],\r\n                        [Waits (count)], [Total wait time (ms)], [Maximum wait time (ms)], [Signal wait time (ms)],\r\n                        [Data Period (ms)],\r\n                        [Server])\r\n  select N'Lock: ' + WS.wait_type as [Type],\r\n         WS.waiting_tasks_count as [Waits (count)],\r\n         WS.wait_time_ms as [Total wait time (ms)],\r\n         WS.max_wait_time_ms as [Maximum wait time (ms)],\r\n         WS.signal_wait_time_ms as [Signal wait time (ms)],\r\n         @dataPeriodMs as [Data Period (ms)],\r\n         @serverName as [Server]\r\n  from sys.dm_os_wait_stats as WS\r\n  where WS.waiting_tasks_count > 0 -- There will always be a wait for a time period thus it is safe to ignore unused waits and leave as an implied 0 [Waits (count)].\r\n  union all\r\n  select N'Latch: ' + LS.latch_class,\r\n         LS.waiting_requests_count as [Waits (count)],\r\n         LS.wait_time_ms as [Total wait time (ms)],\r\n         LS.max_wait_time_ms as [Maximum wait time (ms)],\r\n         0 as [Signal wait time (ms)],\r\n         @dataPeriodMs as [Data Period (ms)],\r\n         @serverName as [Server]\r\n  from sys.dm_os_latch_stats as LS\r\n  where LS.waiting_requests_count > 0;  -- There will always be a wait for a time period thus it is safe to ignore unused waits and leave as an implied 0 [Waits (count)].\r\n\r\n  -- Reset the wait statistics.\r\n  dbcc sqlperf ('sys.dm_os_wait_stats', clear) with no_infomsgs;\r\n  dbcc sqlperf ('sys.dm_os_latch_stats', clear) with no_infomsgs;\r\n\r\nend try\r\nbegin catch\r\n-- Mystery error skip database\r\nend catch;\r\n\r\nselect R.[Type],\r\n       R.[Waits (count)], R.[Total wait time (ms)], R.[Maximum wait time (ms)], R.[Signal wait time (ms)],\r\n       R.[Data Period (ms)],\r\n       R.[Server]\r\nfrom [#Results] as R\r\norder by R.[Type];\r\n");
				using (SqlDataReader sqlDataReader = session.ExecuteReader(spsqlCommand, CommandBehavior.SingleResult | CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						int num = 0;
						string @string = sqlDataReader.GetString(num++);
						long @int = sqlDataReader.GetInt64(num++);
						long int2 = sqlDataReader.GetInt64(num++);
						long int3 = sqlDataReader.GetInt64(num++);
						long int4 = sqlDataReader.GetInt64(num++);
						long int5 = sqlDataReader.GetInt64(num++);
						string string2 = sqlDataReader.GetString(num++);
						SPDatabaseWaitStatisticsProvider.LogWaitStatistic(@string, @int, int2, int3, int4, int5, string2);
					}
				}
			}
		}

		// Token: 0x040047DE RID: 18398
		public const string DefaultName = "job-usage-database-wait-statistics";

		// Token: 0x040047DF RID: 18399
		private const string query = "\r\nset nocount on;\r\n\r\nif object_id(N'tempdb..[#Results]') is not null\r\nbegin\r\n  drop table [#Results];\r\nend;\r\n\r\ncreate table [#Results]\r\n(\r\n  [Id]                     int identity not null\r\n                             primary key,\r\n  [Type]                   nvarchar(150) not null,\r\n  [Waits (count)]          bigint not null,\r\n  [Total wait time (ms)]   bigint not null,\r\n  [Maximum wait time (ms)] bigint not null,\r\n  [Signal wait time (ms)]  bigint not null,\r\n  [Data Period (ms)]       bigint not null,\r\n  [Server]                 nvarchar(128) not null\r\n);\r\n\r\nbegin try\r\n  declare @serverName nvarchar(128) = convert(nvarchar(128), serverproperty('MachineName'));\r\n\r\n  declare @dataPeriodMs int = (select wait_time_ms                                     -- This lock mostly waits so it can serve as an \r\n                               from sys.dm_os_wait_stats                               -- approximation to how long it has been since\r\n                               where wait_type = N'SQLTRACE_INCREMENTAL_FLUSH_SLEEP'); -- wait and latch statistics were last cleared.\r\n\r\n  insert into #Results ([Type],\r\n                        [Waits (count)], [Total wait time (ms)], [Maximum wait time (ms)], [Signal wait time (ms)],\r\n                        [Data Period (ms)],\r\n                        [Server])\r\n  select N'Lock: ' + WS.wait_type as [Type],\r\n         WS.waiting_tasks_count as [Waits (count)],\r\n         WS.wait_time_ms as [Total wait time (ms)],\r\n         WS.max_wait_time_ms as [Maximum wait time (ms)],\r\n         WS.signal_wait_time_ms as [Signal wait time (ms)],\r\n         @dataPeriodMs as [Data Period (ms)],\r\n         @serverName as [Server]\r\n  from sys.dm_os_wait_stats as WS\r\n  where WS.waiting_tasks_count > 0 -- There will always be a wait for a time period thus it is safe to ignore unused waits and leave as an implied 0 [Waits (count)].\r\n  union all\r\n  select N'Latch: ' + LS.latch_class,\r\n         LS.waiting_requests_count as [Waits (count)],\r\n         LS.wait_time_ms as [Total wait time (ms)],\r\n         LS.max_wait_time_ms as [Maximum wait time (ms)],\r\n         0 as [Signal wait time (ms)],\r\n         @dataPeriodMs as [Data Period (ms)],\r\n         @serverName as [Server]\r\n  from sys.dm_os_latch_stats as LS\r\n  where LS.waiting_requests_count > 0;  -- There will always be a wait for a time period thus it is safe to ignore unused waits and leave as an implied 0 [Waits (count)].\r\n\r\n  -- Reset the wait statistics.\r\n  dbcc sqlperf ('sys.dm_os_wait_stats', clear) with no_infomsgs;\r\n  dbcc sqlperf ('sys.dm_os_latch_stats', clear) with no_infomsgs;\r\n\r\nend try\r\nbegin catch\r\n-- Mystery error skip database\r\nend catch;\r\n\r\nselect R.[Type],\r\n       R.[Waits (count)], R.[Total wait time (ms)], R.[Maximum wait time (ms)], R.[Signal wait time (ms)],\r\n       R.[Data Period (ms)],\r\n       R.[Server]\r\nfrom [#Results] as R\r\norder by R.[Type];\r\n";
	}
}
