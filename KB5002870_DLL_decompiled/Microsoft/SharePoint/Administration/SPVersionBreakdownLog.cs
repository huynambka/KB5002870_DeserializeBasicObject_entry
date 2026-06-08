using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("d754fdae-2c05-4dcf-883d-aea5eb5a643c")]
internal class SPVersionBreakdownLog : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-collect-blobsizebyversion";

	private static string s_GetVersionBreakdown = "SELECT ds.siteid,\r\n       ds.docid,\r\n       ds.partition,\r\n       Sum(Cast(docstreams.size AS BIGINT)) AS TotalSizeOfCurrentVersion,\r\n       Count(1)                             AS CountofCurrentVersion,\r\n       Sum(Cast(CASE\r\n                  WHEN docstreams.compressedsize IS NOT NULL THEN\r\n                  docstreams.compressedsize\r\n                  ELSE docstreams.size\r\n                END AS BIGINT))             AS CompressedSize\r\nINTO   #currentversion\r\nFROM   (SELECT DISTINCT siteid,\r\n                        docid,\r\n                        bsn,\r\n                        partition\r\n        FROM   docstostreams(nolock)\r\n        WHERE  histversion = 0) ds\r\n       INNER JOIN docstreams (nolock)\r\n               ON ds.siteid = docstreams.siteid\r\n                  AND ds.docid = docstreams.docid\r\n                  AND ds.bsn = docstreams.bsn\r\n                  AND ds.partition = docstreams.partition\r\nGROUP  BY ds.siteid,\r\n          ds.docid,\r\n          ds.partition\r\n\r\nSELECT siteid,\r\n       docid,\r\n       partition,\r\n       Sum(Cast(size AS BIGINT)) AS TotalSizeOfDoc,\r\n       Count(1)                  AS CountOfAllBlobs,\r\n       Sum(Cast(CASE\r\n                  WHEN docstreams.compressedsize IS NOT NULL THEN\r\n                  docstreams.compressedsize\r\n                  ELSE size\r\n                END AS BIGINT))  AS TotalCompressedSize\r\nINTO   #allblobs\r\nFROM   docstreams\r\nGROUP  BY siteid,\r\n          docid,\r\n          partition\r\n\r\nSELECT cv.*,\r\n       cb.totalsizeofdoc,\r\n       cb.countofallblobs,\r\n       (SELECT TOP 1 extension\r\n        FROM   alldocs ad (nolock)\r\n        WHERE  ad.siteid = cv.siteid\r\n               AND ad.id = cv.docid) AS Extension,\r\n       cb.totalcompressedsize\r\nINTO   #joined\r\nFROM   #currentversion cv\r\n       INNER JOIN #allblobs cb\r\n               ON cb.siteid = cv.siteid\r\n                  AND cb.docid = cv.docid\r\n                  AND cb.partition = cv.partition\r\n\r\nSELECT LEFT(extension, 10)                        AS Extension,\r\n       Cast(partition AS INT)                     AS Partition,\r\n       Sum(totalsizeofcurrentversion)             AS TotalSizeOfCurrentVersion,\r\n       Sum(Cast(countofcurrentversion AS BIGINT)) AS CountOfCurrentVersion,\r\n       Sum(totalsizeofdoc)                        AS TotalSize,\r\n       Sum(Cast(countofallblobs AS BIGINT))       AS TotalBlobs,\r\n       Sum(totalcompressedsize)                   AS TotalCompressedSize,\r\n       Sum(compressedsize)                        AS\r\n       CurrentVersionCompressedSize\r\nFROM   #joined\r\nGROUP  BY extension,\r\n          partition\r\n";

	private DateTime ExpectedEndTime;

	public override string DisplayName => "CollectBlobSizeByVersion";

	public override string Description => "job to collect blob corpus size by version";

	public SPVersionBreakdownLog()
	{
	}

	public SPVersionBreakdownLog(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		ExpectedEndTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
		base.Execute(jobState);
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if (!jobState.ShouldStop)
		{
			if (DateTime.Now > ExpectedEndTime)
			{
				jobState?.Pause();
			}
			else
			{
				CollectData(contentDatabase.ReadOnlyIntentSqlSession, contentDatabase.Server, contentDatabase.DisplayName);
			}
		}
	}

	private void CollectData(SqlSession session, string serverName, string databaseName)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetQuery(s_GetVersionBreakdown);
		try
		{
			using SqlDataReader sqlDataReader = session.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			if (sqlDataReader != null && sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					VersionBreakdownLog versionBreakdownLog = new VersionBreakdownLog(serverName, databaseName, SafeReaderProxy<string>("Extension", sqlDataReader), SafeReaderProxy<int>("Partition", sqlDataReader), SafeReaderProxy<long>("TotalSizeOfCurrentVersion", sqlDataReader), SafeReaderProxy<long>("CountOfCurrentVersion", sqlDataReader), SafeReaderProxy<long>("TotalSize", sqlDataReader), SafeReaderProxy<long>("TotalBlobs", sqlDataReader), SafeReaderProxy<long>("TotalCompressedSize", sqlDataReader), SafeReaderProxy<long>("CurrentVersionCompressedSize", sqlDataReader));
					versionBreakdownLog.WriteLog();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(33649812u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPVersionBreakdownLog: Error in CollectData method: {0}", ex);
		}
	}

	private T SafeReaderProxy<T>(string key, SqlDataReader dr)
	{
		object obj = dr[key];
		if (Convert.IsDBNull(obj))
		{
			return default(T);
		}
		return (T)obj;
	}
}
