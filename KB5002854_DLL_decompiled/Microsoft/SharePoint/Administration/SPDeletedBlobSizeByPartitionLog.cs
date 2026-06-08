using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("d5e0a46e-6bff-4e19-b32c-4a782152b6ea")]
internal class SPDeletedBlobSizeByPartitionLog : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-collect-deletedblobsizebypartition";

	private static string s_GetDeletedBlobSizeByPartition = "select CAST(Partition AS int) AS Partition, COUNT(1) as count,SUM(Cast(size as bigint)) as Size from deletedabsblob (nolock)\r\ngroup by partition";

	private DateTime ExpectedEndTime;

	public override string DisplayName => "CollectDeletedBlobSizeByPartition";

	public override string Description => "job to deleted blob corpus size by partition";

	public SPDeletedBlobSizeByPartitionLog()
	{
	}

	public SPDeletedBlobSizeByPartitionLog(string name, SPWebApplication webApplication)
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
		sPSqlCommand.SetQuery(s_GetDeletedBlobSizeByPartition);
		try
		{
			using SqlDataReader sqlDataReader = session.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			if (sqlDataReader != null && sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					DeletedBlobSizeByPartitionLog deletedBlobSizeByPartitionLog = new DeletedBlobSizeByPartitionLog(serverName, databaseName, SafeReaderProxy<int>("Partition", sqlDataReader), SafeReaderProxy<int>("count", sqlDataReader), SafeReaderProxy<long>("Size", sqlDataReader));
					deletedBlobSizeByPartitionLog.WriteLog();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(33649811u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPDeletedBlobSizeByPartitionLog: Error in CollectData method: {0}", ex);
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
