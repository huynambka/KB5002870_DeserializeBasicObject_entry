using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("b78528f5-bb4c-4f8e-aaaa-92840de5157c")]
internal class TableRowCountScraperLog : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-collect-row-count";

	private static string s_RowCountScapingString = "\r\n        SELECT DB_Name() AS DatabaseName,\r\n        Object_name(ps.object_id) AS TableName,\r\n        ISNULL(i.Name,'Heap') AS IndexName,\r\n        row_count AS [RowCount],\r\n        in_row_data_page_count AS [InRowDataPages],\r\n        in_row_used_page_count AS [InRowUsedPages],\r\n        in_row_reserved_page_count AS [InRowReservedPages],\r\n        lob_used_page_count AS [LobUsedPages],\r\n        lob_reserved_page_count AS [LobReservedPages],\r\n        row_overflow_used_page_count AS [RowOverflowUsedPages],\r\n        row_overflow_reserved_page_count AS [RowOverflowReservedPages],\r\n        used_page_count AS [TotalUsedPageCount],\r\n        reserved_page_count AS [TotalReservedPageCount],\r\n        p.data_compression_desc AS [Compression]\r\n        FROM sys.dm_db_partition_stats ps\r\n        INNER JOIN sys.indexes i ON ps.object_id = i.object_id AND ps.index_id = i.index_id\r\n        INNER JOIN sys.partitions p ON ps.partition_id = p.partition_id\r\n        WHERE row_count > 0\r\n        ";

	private DateTime ExpectedEndTime;

	public override string DisplayName => "CollectRowCount";

	public override string Description => "job to collect row counts of every database";

	public TableRowCountScraperLog()
	{
	}

	public TableRowCountScraperLog(string name, SPWebApplication webApplication)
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
				CollectData(contentDatabase.SqlSession, contentDatabase.Server);
			}
		}
	}

	private void CollectData(SqlSession session, string serverName)
	{
		long num = 0L;
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.SetQuery(s_RowCountScapingString);
		try
		{
			using SqlDataReader sqlDataReader = session.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			if (sqlDataReader != null && sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					TableIndexRowCount tableIndexRowCount = new TableIndexRowCount(serverName, SafeReaderProxy<string>("DatabaseName", sqlDataReader), SafeReaderProxy<string>("TableName", sqlDataReader), SafeReaderProxy<string>("IndexName", sqlDataReader), SafeReaderProxy<long>("RowCount", sqlDataReader), SafeReaderProxy<long>("InRowDataPages", sqlDataReader), SafeReaderProxy<long>("InRowUsedPages", sqlDataReader), SafeReaderProxy<long>("InRowReservedPages", sqlDataReader), SafeReaderProxy<long>("LobUsedPages", sqlDataReader), SafeReaderProxy<long>("LobReservedPages", sqlDataReader), SafeReaderProxy<long>("RowOverflowUsedPages", sqlDataReader), SafeReaderProxy<long>("RowOverflowReservedPages", sqlDataReader), SafeReaderProxy<long>("TotalUsedPageCount", sqlDataReader), SafeReaderProxy<long>("TotalReservedPageCount", sqlDataReader), SafeReaderProxy<string>("Compression", sqlDataReader));
					tableIndexRowCount.WriteLog();
					num++;
				}
				ULS.SendTraceTag(23863630u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TableRowCountScraperLog: Data reader returned row count: {0}", num);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23863631u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "TableRowCountScraperLog: Error in CollectData method: {0}", ex);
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
