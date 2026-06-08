using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("76771d34-0498-4e09-934b-9c1bc2c27120")]
internal class SPGetDatabaseStatsJob : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-collect-database-statistics";

	private static string s_GetLocatorStats = "\r\nSELECT ABSLocatorId, COUNT(1) as Count\r\nFROM DocStreams with (NoLock,INDEX(DocStreams_ABSLocatorIdABSId))\r\nWHERE ABSLocatorId is not null\r\nGROUP BY ABSLocatorId\r\n";

	private DateTime ExpectedEndTime;

	public override string DisplayName => "CollectABSLocatorStats";

	public override string Description => "job to collect ABS locator stats";

	public SPGetDatabaseStatsJob()
	{
	}

	public SPGetDatabaseStatsJob(string name, SPWebApplication webApplication)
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
		sPSqlCommand.SetQuery(s_GetLocatorStats);
		try
		{
			using SqlDataReader sqlDataReader = session.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			if (sqlDataReader != null && sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					ABSLocatorStatsLog aBSLocatorStatsLog = new ABSLocatorStatsLog(serverName, databaseName, SafeReaderProxy<string>("ABSLocatorId", sqlDataReader), SafeReaderProxy<int>("Count", sqlDataReader));
					aBSLocatorStatsLog.WriteLog();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25712518u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPGetDatabaseStatsJob: Error in CollectData method: {0}", ex);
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
