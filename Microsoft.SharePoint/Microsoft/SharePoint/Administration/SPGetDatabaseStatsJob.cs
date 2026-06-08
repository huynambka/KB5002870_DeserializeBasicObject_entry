using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B8F RID: 2959
	[Guid("76771d34-0498-4e09-934b-9c1bc2c27120")]
	internal class SPGetDatabaseStatsJob : SPContentDatabaseJobDefinition
	{
		// Token: 0x06007DA9 RID: 32169 RVA: 0x00396E4E File Offset: 0x0039504E
		public SPGetDatabaseStatsJob()
		{
		}

		// Token: 0x06007DAA RID: 32170 RVA: 0x00396E56 File Offset: 0x00395056
		public SPGetDatabaseStatsJob(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x17002498 RID: 9368
		// (get) Token: 0x06007DAB RID: 32171 RVA: 0x00396E60 File Offset: 0x00395060
		public override string DisplayName
		{
			get
			{
				return "CollectABSLocatorStats";
			}
		}

		// Token: 0x17002499 RID: 9369
		// (get) Token: 0x06007DAC RID: 32172 RVA: 0x00396E67 File Offset: 0x00395067
		public override string Description
		{
			get
			{
				return "job to collect ABS locator stats";
			}
		}

		// Token: 0x06007DAD RID: 32173 RVA: 0x00396E6E File Offset: 0x0039506E
		public override void Execute(SPJobState jobState)
		{
			this.ExpectedEndTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
			base.Execute(jobState);
		}

		// Token: 0x06007DAE RID: 32174 RVA: 0x00396E94 File Offset: 0x00395094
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
			this.CollectData(contentDatabase.ReadOnlyIntentSqlSession, contentDatabase.Server, contentDatabase.DisplayName);
		}

		// Token: 0x06007DAF RID: 32175 RVA: 0x00396ED4 File Offset: 0x003950D4
		private void CollectData(SqlSession session, string serverName, string databaseName)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetQuery(SPGetDatabaseStatsJob.s_GetLocatorStats);
				try
				{
					using (SqlDataReader sqlDataReader = session.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader != null && sqlDataReader.HasRows)
						{
							while (sqlDataReader.Read())
							{
								ABSLocatorStatsLog abslocatorStatsLog = new ABSLocatorStatsLog(serverName, databaseName, this.SafeReaderProxy<string>("ABSLocatorId", sqlDataReader), this.SafeReaderProxy<int>("Count", sqlDataReader));
								abslocatorStatsLog.WriteLog();
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25712518U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPGetDatabaseStatsJob: Error in CollectData method: {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x06007DB0 RID: 32176 RVA: 0x00396FA8 File Offset: 0x003951A8
		private T SafeReaderProxy<T>(string key, SqlDataReader dr)
		{
			object obj = dr[key];
			if (Convert.IsDBNull(obj))
			{
				return default(T);
			}
			return (T)((object)obj);
		}

		// Token: 0x0400468B RID: 18059
		internal const string DefaultName = "job-collect-database-statistics";

		// Token: 0x0400468C RID: 18060
		private static string s_GetLocatorStats = "\r\nSELECT ABSLocatorId, COUNT(1) as Count\r\nFROM DocStreams with (NoLock,INDEX(DocStreams_ABSLocatorIdABSId))\r\nWHERE ABSLocatorId is not null\r\nGROUP BY ABSLocatorId\r\n";

		// Token: 0x0400468D RID: 18061
		private DateTime ExpectedEndTime;
	}
}
