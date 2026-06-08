using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B91 RID: 2961
	[Guid("d754fdae-2c05-4dcf-883d-aea5eb5a643c")]
	internal class SPVersionBreakdownLog : SPContentDatabaseJobDefinition
	{
		// Token: 0x06007DBB RID: 32187 RVA: 0x00397181 File Offset: 0x00395381
		public SPVersionBreakdownLog()
		{
		}

		// Token: 0x06007DBC RID: 32188 RVA: 0x00397189 File Offset: 0x00395389
		public SPVersionBreakdownLog(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x1700249C RID: 9372
		// (get) Token: 0x06007DBD RID: 32189 RVA: 0x00397193 File Offset: 0x00395393
		public override string DisplayName
		{
			get
			{
				return "CollectBlobSizeByVersion";
			}
		}

		// Token: 0x1700249D RID: 9373
		// (get) Token: 0x06007DBE RID: 32190 RVA: 0x0039719A File Offset: 0x0039539A
		public override string Description
		{
			get
			{
				return "job to collect blob corpus size by version";
			}
		}

		// Token: 0x06007DBF RID: 32191 RVA: 0x003971A1 File Offset: 0x003953A1
		public override void Execute(SPJobState jobState)
		{
			this.ExpectedEndTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
			base.Execute(jobState);
		}

		// Token: 0x06007DC0 RID: 32192 RVA: 0x003971C7 File Offset: 0x003953C7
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

		// Token: 0x06007DC1 RID: 32193 RVA: 0x00397208 File Offset: 0x00395408
		private void CollectData(SqlSession session, string serverName, string databaseName)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetQuery(SPVersionBreakdownLog.s_GetVersionBreakdown);
				try
				{
					using (SqlDataReader sqlDataReader = session.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader != null && sqlDataReader.HasRows)
						{
							while (sqlDataReader.Read())
							{
								VersionBreakdownLog versionBreakdownLog = new VersionBreakdownLog(serverName, databaseName, this.SafeReaderProxy<string>("Extension", sqlDataReader), this.SafeReaderProxy<int>("Partition", sqlDataReader), this.SafeReaderProxy<long>("TotalSizeOfCurrentVersion", sqlDataReader), this.SafeReaderProxy<long>("CountOfCurrentVersion", sqlDataReader), this.SafeReaderProxy<long>("TotalSize", sqlDataReader), this.SafeReaderProxy<long>("TotalBlobs", sqlDataReader), this.SafeReaderProxy<long>("TotalCompressedSize", sqlDataReader), this.SafeReaderProxy<long>("CurrentVersionCompressedSize", sqlDataReader));
								versionBreakdownLog.WriteLog();
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(33649812U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPVersionBreakdownLog: Error in CollectData method: {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x06007DC2 RID: 32194 RVA: 0x00397328 File Offset: 0x00395528
		private T SafeReaderProxy<T>(string key, SqlDataReader dr)
		{
			object obj = dr[key];
			if (Convert.IsDBNull(obj))
			{
				return default(T);
			}
			return (T)((object)obj);
		}

		// Token: 0x04004691 RID: 18065
		internal const string DefaultName = "job-collect-blobsizebyversion";

		// Token: 0x04004692 RID: 18066
		private static string s_GetVersionBreakdown = "SELECT ds.siteid,\r\n       ds.docid,\r\n       ds.partition,\r\n       Sum(Cast(docstreams.size AS BIGINT)) AS TotalSizeOfCurrentVersion,\r\n       Count(1)                             AS CountofCurrentVersion,\r\n       Sum(Cast(CASE\r\n                  WHEN docstreams.compressedsize IS NOT NULL THEN\r\n                  docstreams.compressedsize\r\n                  ELSE docstreams.size\r\n                END AS BIGINT))             AS CompressedSize\r\nINTO   #currentversion\r\nFROM   (SELECT DISTINCT siteid,\r\n                        docid,\r\n                        bsn,\r\n                        partition\r\n        FROM   docstostreams(nolock)\r\n        WHERE  histversion = 0) ds\r\n       INNER JOIN docstreams (nolock)\r\n               ON ds.siteid = docstreams.siteid\r\n                  AND ds.docid = docstreams.docid\r\n                  AND ds.bsn = docstreams.bsn\r\n                  AND ds.partition = docstreams.partition\r\nGROUP  BY ds.siteid,\r\n          ds.docid,\r\n          ds.partition\r\n\r\nSELECT siteid,\r\n       docid,\r\n       partition,\r\n       Sum(Cast(size AS BIGINT)) AS TotalSizeOfDoc,\r\n       Count(1)                  AS CountOfAllBlobs,\r\n       Sum(Cast(CASE\r\n                  WHEN docstreams.compressedsize IS NOT NULL THEN\r\n                  docstreams.compressedsize\r\n                  ELSE size\r\n                END AS BIGINT))  AS TotalCompressedSize\r\nINTO   #allblobs\r\nFROM   docstreams\r\nGROUP  BY siteid,\r\n          docid,\r\n          partition\r\n\r\nSELECT cv.*,\r\n       cb.totalsizeofdoc,\r\n       cb.countofallblobs,\r\n       (SELECT TOP 1 extension\r\n        FROM   alldocs ad (nolock)\r\n        WHERE  ad.siteid = cv.siteid\r\n               AND ad.id = cv.docid) AS Extension,\r\n       cb.totalcompressedsize\r\nINTO   #joined\r\nFROM   #currentversion cv\r\n       INNER JOIN #allblobs cb\r\n               ON cb.siteid = cv.siteid\r\n                  AND cb.docid = cv.docid\r\n                  AND cb.partition = cv.partition\r\n\r\nSELECT LEFT(extension, 10)                        AS Extension,\r\n       Cast(partition AS INT)                     AS Partition,\r\n       Sum(totalsizeofcurrentversion)             AS TotalSizeOfCurrentVersion,\r\n       Sum(Cast(countofcurrentversion AS BIGINT)) AS CountOfCurrentVersion,\r\n       Sum(totalsizeofdoc)                        AS TotalSize,\r\n       Sum(Cast(countofallblobs AS BIGINT))       AS TotalBlobs,\r\n       Sum(totalcompressedsize)                   AS TotalCompressedSize,\r\n       Sum(compressedsize)                        AS\r\n       CurrentVersionCompressedSize\r\nFROM   #joined\r\nGROUP  BY extension,\r\n          partition\r\n";

		// Token: 0x04004693 RID: 18067
		private DateTime ExpectedEndTime;
	}
}
