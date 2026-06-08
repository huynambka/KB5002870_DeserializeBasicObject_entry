using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AnalysisEngineConfigurationApi
{
	private const string StateKeyName = "State";

	private const string EngineName = "Engine";

	private const string EnginePausedState = "EnginePaused";

	private readonly Guid searchServiceApplicationId;

	public AnalysisEngineConfigurationApi(SearchServiceApplication searchApplication)
	{
		searchServiceApplicationId = ((SPPersistedObject)searchApplication).Id;
	}

	private SearchServiceApplication GetSearchServiceApplication()
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new AnalysisEngineDbException("No SharePoint farm available");
		}
		SearchServiceApplication searchServiceApplication = local.GetObject(searchServiceApplicationId) as SearchServiceApplication;
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
		{
			throw new AnalysisEngineDbException("Could not find search service application with id " + searchServiceApplicationId);
		}
		return searchServiceApplication;
	}

	private SearchAdminDatabase GetDBInstance()
	{
		int i = 0;
		TimeSpan timeout = TimeSpan.FromSeconds(10.0);
		double num = 30.0 * timeout.TotalSeconds;
		for (; i < 30; i++)
		{
			try
			{
				SearchServiceApplication searchServiceApplication = GetSearchServiceApplication();
				if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null)
				{
					SearchAdminDatabase searchAdminDatabase = searchServiceApplication.SearchAdminDatabase;
					if ((SPPersistedObject)(object)searchAdminDatabase != (SPPersistedObject)null)
					{
						return searchAdminDatabase;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5294285u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Got an exception when trying to get admin database, exception {0}", ex);
			}
			ULS.SendTraceTag(5294286u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Unable to get admin database, will retry in {0} seconds", timeout.TotalSeconds);
			Thread.Sleep(timeout);
		}
		string text = $"No search admin database currently available on the search service application with id {searchServiceApplicationId} after retrying for {num} seconds";
		ULS.SendTraceTag(5294287u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, text);
		throw new AnalysisEngineDbException(text);
	}

	public List<string> GetAnalyses()
	{
		List<string> list = new List<string>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetAnalysisEngineConfigurationAnalyses");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		using SqlDataReader sqlDataReader = GetDBInstance().SqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			list.Add(sqlDataReader.GetString(0));
		}
		return list;
	}

	public Dictionary<string, AnalysisEngineConfigurationValue> GetAnalysisConfiguration(string analysis)
	{
		Dictionary<string, AnalysisEngineConfigurationValue> dictionary = new Dictionary<string, AnalysisEngineConfigurationValue>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetAnalysisEngineConfiguration");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@Analysis", analysis));
		using SqlDataReader sqlDataReader = GetDBInstance().SqlSession.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			dictionary[sqlDataReader.GetString(0)] = new AnalysisEngineConfigurationValue
			{
				Value = (sqlDataReader.IsDBNull(1) ? null : sqlDataReader.GetString(1)),
				ShadowValue = (sqlDataReader.IsDBNull(2) ? null : sqlDataReader.GetString(2)),
				Hidden = sqlDataReader.GetBoolean(3)
			};
		}
		return dictionary;
	}

	public void SetAnalysisConfigurationKey(string analysis, string key, AnalysisEngineConfigurationValue value, AnalysisEngineSqlSession sqlSession = null)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetAnalysisEngineConfigurationKey");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@Analysis", analysis));
		sqlCommand.Parameters.Add(new SqlParameter("@Key", key));
		sqlCommand.Parameters.Add(new SqlParameter("@Value", value.Value ?? Convert.DBNull));
		sqlCommand.Parameters.Add(new SqlParameter("@ShadowValue", value.ShadowValue ?? Convert.DBNull));
		sqlCommand.Parameters.Add(new SqlParameter("@Hidden", value.Hidden));
		if (sqlSession == null)
		{
			GetDBInstance().SqlSession.ExecuteNonQuery(sqlCommand);
		}
		else
		{
			sqlSession.SqlSession.ExecuteNonQuery(sqlCommand);
		}
	}

	public void DeleteAnalysisEngineConfiguration(string analysis, AnalysisEngineSqlSession sqlSession = null)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteAnalysisEngineConfiguration");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add(new SqlParameter("@Analysis", analysis));
		if (sqlSession == null)
		{
			GetDBInstance().SqlSession.ExecuteNonQuery(sqlCommand);
		}
		else
		{
			sqlSession.SqlSession.ExecuteNonQuery(sqlCommand);
		}
	}

	public AnalysisEngineSqlSession BeginTransaction()
	{
		return new AnalysisEngineSqlSession(TransactionalSqlSession.GetSession(((SPDatabase)GetDBInstance()).DatabaseConnectionString));
	}

	public void PostRestore()
	{
		ULS.SendTraceTag(1572890u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Resetting analysis engine configuration on post restore.");
		bool flag = false;
		bool enginePaused = IsEnginePaused();
		AnalysisEngineSqlSession analysisEngineSqlSession = BeginTransaction();
		try
		{
			List<string> analyses = GetAnalyses();
			analyses.RemoveAll((string name) => name == "Engine");
			foreach (string item in analyses)
			{
				PostRestore(item, enginePaused, analysisEngineSqlSession);
			}
			flag = true;
		}
		finally
		{
			if (flag)
			{
				analysisEngineSqlSession.CommitTransaction();
			}
			else
			{
				analysisEngineSqlSession.RollbackTransaction();
			}
			analysisEngineSqlSession.Dispose();
		}
		ULS.SendTraceTag(1572891u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Reset of analysis engine configuration on post restore completed.");
	}

	private bool IsEnginePaused()
	{
		List<string> analyses = GetAnalyses();
		analyses.RemoveAll((string name) => name == "Engine");
		return analyses.Select(GetAnalysisConfiguration).Any((Dictionary<string, AnalysisEngineConfigurationValue> cfg) => cfg.ContainsKey("State") && cfg["State"].Value == "EnginePaused");
	}

	private void PostRestore(string analysisName, bool enginePaused, AnalysisEngineSqlSession session)
	{
		SetAnalysisConfigurationKey(analysisName, "PreviousState", new AnalysisEngineConfigurationValue
		{
			Hidden = true,
			Value = (enginePaused ? "Restore" : "Stopped")
		}, session);
		SetAnalysisConfigurationKey(analysisName, "State", new AnalysisEngineConfigurationValue
		{
			Hidden = true,
			Value = (enginePaused ? "EnginePaused" : "Restore")
		}, session);
	}
}
