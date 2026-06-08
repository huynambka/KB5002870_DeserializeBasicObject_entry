using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B90 RID: 2960
	[Guid("d5e0a46e-6bff-4e19-b32c-4a782152b6ea")]
	internal class SPDeletedBlobSizeByPartitionLog : SPContentDatabaseJobDefinition
	{
		// Token: 0x06007DB2 RID: 32178 RVA: 0x00396FE1 File Offset: 0x003951E1
		public SPDeletedBlobSizeByPartitionLog()
		{
		}

		// Token: 0x06007DB3 RID: 32179 RVA: 0x00396FE9 File Offset: 0x003951E9
		public SPDeletedBlobSizeByPartitionLog(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x1700249A RID: 9370
		// (get) Token: 0x06007DB4 RID: 32180 RVA: 0x00396FF3 File Offset: 0x003951F3
		public override string DisplayName
		{
			get
			{
				return "CollectDeletedBlobSizeByPartition";
			}
		}

		// Token: 0x1700249B RID: 9371
		// (get) Token: 0x06007DB5 RID: 32181 RVA: 0x00396FFA File Offset: 0x003951FA
		public override string Description
		{
			get
			{
				return "job to deleted blob corpus size by partition";
			}
		}

		// Token: 0x06007DB6 RID: 32182 RVA: 0x00397001 File Offset: 0x00395201
		public override void Execute(SPJobState jobState)
		{
			this.ExpectedEndTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
			base.Execute(jobState);
		}

		// Token: 0x06007DB7 RID: 32183 RVA: 0x00397027 File Offset: 0x00395227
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

		// Token: 0x06007DB8 RID: 32184 RVA: 0x00397068 File Offset: 0x00395268
		private void CollectData(SqlSession session, string serverName, string databaseName)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetQuery(SPDeletedBlobSizeByPartitionLog.s_GetDeletedBlobSizeByPartition);
				try
				{
					using (SqlDataReader sqlDataReader = session.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader != null && sqlDataReader.HasRows)
						{
							while (sqlDataReader.Read())
							{
								DeletedBlobSizeByPartitionLog deletedBlobSizeByPartitionLog = new DeletedBlobSizeByPartitionLog(serverName, databaseName, this.SafeReaderProxy<int>("Partition", sqlDataReader), this.SafeReaderProxy<int>("count", sqlDataReader), this.SafeReaderProxy<long>("Size", sqlDataReader));
								deletedBlobSizeByPartitionLog.WriteLog();
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(33649811U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPDeletedBlobSizeByPartitionLog: Error in CollectData method: {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x06007DB9 RID: 32185 RVA: 0x00397148 File Offset: 0x00395348
		private T SafeReaderProxy<T>(string key, SqlDataReader dr)
		{
			object obj = dr[key];
			if (Convert.IsDBNull(obj))
			{
				return default(T);
			}
			return (T)((object)obj);
		}

		// Token: 0x0400468E RID: 18062
		internal const string DefaultName = "job-collect-deletedblobsizebypartition";

		// Token: 0x0400468F RID: 18063
		private static string s_GetDeletedBlobSizeByPartition = "select CAST(Partition AS int) AS Partition, COUNT(1) as count,SUM(Cast(size as bigint)) as Size from deletedabsblob (nolock)\r\ngroup by partition";

		// Token: 0x04004690 RID: 18064
		private DateTime ExpectedEndTime;
	}
}
