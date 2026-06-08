using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B94 RID: 2964
	[Guid("b78528f5-bb4c-4f8e-aaaa-92840de5157c")]
	internal class TableRowCountScraperLog : SPContentDatabaseJobDefinition
	{
		// Token: 0x06007DD1 RID: 32209 RVA: 0x003976BD File Offset: 0x003958BD
		public TableRowCountScraperLog()
		{
		}

		// Token: 0x06007DD2 RID: 32210 RVA: 0x003976C5 File Offset: 0x003958C5
		public TableRowCountScraperLog(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170024A0 RID: 9376
		// (get) Token: 0x06007DD3 RID: 32211 RVA: 0x003976CF File Offset: 0x003958CF
		public override string DisplayName
		{
			get
			{
				return "CollectRowCount";
			}
		}

		// Token: 0x170024A1 RID: 9377
		// (get) Token: 0x06007DD4 RID: 32212 RVA: 0x003976D6 File Offset: 0x003958D6
		public override string Description
		{
			get
			{
				return "job to collect row counts of every database";
			}
		}

		// Token: 0x06007DD5 RID: 32213 RVA: 0x003976DD File Offset: 0x003958DD
		public override void Execute(SPJobState jobState)
		{
			this.ExpectedEndTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
			base.Execute(jobState);
		}

		// Token: 0x06007DD6 RID: 32214 RVA: 0x00397703 File Offset: 0x00395903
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
			this.CollectData(contentDatabase.SqlSession, contentDatabase.Server);
		}

		// Token: 0x06007DD7 RID: 32215 RVA: 0x0039773C File Offset: 0x0039593C
		private void CollectData(SqlSession session, string serverName)
		{
			long num = 0L;
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetQuery(TableRowCountScraperLog.s_RowCountScapingString);
				try
				{
					using (SqlDataReader sqlDataReader = session.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader != null && sqlDataReader.HasRows)
						{
							while (sqlDataReader.Read())
							{
								TableIndexRowCount tableIndexRowCount = new TableIndexRowCount(serverName, this.SafeReaderProxy<string>("DatabaseName", sqlDataReader), this.SafeReaderProxy<string>("TableName", sqlDataReader), this.SafeReaderProxy<string>("IndexName", sqlDataReader), this.SafeReaderProxy<long>("RowCount", sqlDataReader), this.SafeReaderProxy<long>("InRowDataPages", sqlDataReader), this.SafeReaderProxy<long>("InRowUsedPages", sqlDataReader), this.SafeReaderProxy<long>("InRowReservedPages", sqlDataReader), this.SafeReaderProxy<long>("LobUsedPages", sqlDataReader), this.SafeReaderProxy<long>("LobReservedPages", sqlDataReader), this.SafeReaderProxy<long>("RowOverflowUsedPages", sqlDataReader), this.SafeReaderProxy<long>("RowOverflowReservedPages", sqlDataReader), this.SafeReaderProxy<long>("TotalUsedPageCount", sqlDataReader), this.SafeReaderProxy<long>("TotalReservedPageCount", sqlDataReader), this.SafeReaderProxy<string>("Compression", sqlDataReader));
								tableIndexRowCount.WriteLog();
								num += 1L;
							}
							ULS.SendTraceTag(23863630U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TableRowCountScraperLog: Data reader returned row count: {0}", new object[] { num });
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23863631U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "TableRowCountScraperLog: Error in CollectData method: {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x06007DD8 RID: 32216 RVA: 0x00397904 File Offset: 0x00395B04
		private T SafeReaderProxy<T>(string key, SqlDataReader dr)
		{
			object obj = dr[key];
			if (Convert.IsDBNull(obj))
			{
				return default(T);
			}
			return (T)((object)obj);
		}

		// Token: 0x040046B0 RID: 18096
		internal const string DefaultName = "job-collect-row-count";

		// Token: 0x040046B1 RID: 18097
		private static string s_RowCountScapingString = "\r\n        SELECT DB_Name() AS DatabaseName,\r\n        Object_name(ps.object_id) AS TableName,\r\n        ISNULL(i.Name,'Heap') AS IndexName,\r\n        row_count AS [RowCount],\r\n        in_row_data_page_count AS [InRowDataPages],\r\n        in_row_used_page_count AS [InRowUsedPages],\r\n        in_row_reserved_page_count AS [InRowReservedPages],\r\n        lob_used_page_count AS [LobUsedPages],\r\n        lob_reserved_page_count AS [LobReservedPages],\r\n        row_overflow_used_page_count AS [RowOverflowUsedPages],\r\n        row_overflow_reserved_page_count AS [RowOverflowReservedPages],\r\n        used_page_count AS [TotalUsedPageCount],\r\n        reserved_page_count AS [TotalReservedPageCount],\r\n        p.data_compression_desc AS [Compression]\r\n        FROM sys.dm_db_partition_stats ps\r\n        INNER JOIN sys.indexes i ON ps.object_id = i.object_id AND ps.index_id = i.index_id\r\n        INNER JOIN sys.partitions p ON ps.partition_id = p.partition_id\r\n        WHERE row_count > 0\r\n        ";

		// Token: 0x040046B2 RID: 18098
		private DateTime ExpectedEndTime;
	}
}
