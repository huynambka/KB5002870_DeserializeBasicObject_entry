using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Administration;

internal class OOTBAnalysisEngineConfiguration
{
	private sealed class SqlSessionWrapper
	{
		private readonly SqlSession oSession;

		private readonly ISqlSession spSession;

		public SqlSessionWrapper(SqlSession oSession)
		{
			this.oSession = oSession;
		}

		public SqlSessionWrapper(ISqlSession spSession)
		{
			this.spSession = spSession;
		}

		public int ExecuteNonQuery(SqlCommand command)
		{
			if (oSession != null)
			{
				return oSession.ExecuteNonQuery(command);
			}
			return spSession.ExecuteNonQuery(command);
		}
	}

	private readonly string SearchAnalyticsName = "SearchAnalytics";

	private readonly string SearchReportsName = "SearchReports";

	private readonly string UsageAnalyticsName = "UsageAnalytics";

	private bool installedTemporaryProceedures;

	private readonly Dictionary<string, string> SearchAnalyticsConfiguration = new Dictionary<string, string>
	{
		{
			"DisableBinaryFormat",
			bool.FalseString
		},
		{
			"DisableCompressedFormat",
			bool.FalseString
		},
		{ "Assembly", "Microsoft.Ceres.SearchAnalytics.Analytics.MasterAnalysis, Microsoft.Ceres.SearchAnalytics.Analytics, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" },
		{
			"KeepAllFiles",
			bool.FalseString
		},
		{ "SplitFactor", "0" },
		{ "AnchorsOutputPath", "C:\\Program Files\\Microsoft Office Servers Debug\\16.0\\Data\\LinkAnalysisOutput" },
		{
			"AdminDBConnectionString",
			string.Empty
		},
		{
			"SearchSettingsDBConnectionString",
			string.Empty
		},
		{
			"DBConnectionString",
			string.Empty
		},
		{ "AnchorsOutputMode", "flow" },
		{
			"EnableSocialDistanceCalculation",
			bool.TrueString
		},
		{ "SocialOutputMode", "flow" },
		{ "LinkAnalysis_AuthorityGain", "0" },
		{ "LinkAnalysis_WeightAmplification", "1" },
		{ "ClicksAnalysis_NumberOfDays", "30" },
		{ "ClicksAnalysis_SiteClicksChangeThreshold", "0.5" },
		{ "ClicksAnalysis_SiteClicksMinCutoff", "30" },
		{ "ClickDistance_LinksTest", "0" },
		{ "ClickDistance_ClickDistanceDemoted", "100" },
		{ "ClickDistance_ClickDistanceDefault", "15" },
		{ "ClickDistance_ClickDistanceIterations", "30" },
		{
			"ClickDistance_LinksTestConnectionString",
			string.Empty
		},
		{
			"ClickDistance_LinksTestTable",
			string.Empty
		},
		{ "DeepLink_GoodSitePercentile", "10" },
		{ "DeepLink_FairSitePercentile", "40" },
		{ "DeepLink_Max", "8" },
		{ "DeepLink_UrlExtentions", ";ascx;asp;aspx;htm;html;jhtml;js;mht;mhtml;mspx;php" },
		{
			"EnableRecommendedSitesAnalysis",
			bool.TrueString
		},
		{ "CommunalSiteRecommendationThreshold", "500" }
	};

	private readonly Dictionary<string, string> SearchReportsConfiguration = new Dictionary<string, string>
	{
		{
			"DisableBinaryFormat",
			bool.FalseString
		},
		{
			"DisableCompressedFormat",
			bool.FalseString
		},
		{ "Assembly", "Microsoft.Ceres.SearchAnalytics.Analytics.SearchReportsAnalysis.SearchReportsAnalysis, Microsoft.Ceres.SearchAnalytics.Analytics, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" },
		{
			"KeepAllFiles",
			bool.FalseString
		},
		{ "SplitFactor", "0" },
		{
			"LinkDBConnectionString",
			string.Empty
		}
	};

	private readonly Dictionary<string, string> UsageAnalyticsConfiguration = new Dictionary<string, string>
	{
		{
			"DisableBinaryFormat",
			bool.FalseString
		},
		{
			"DisableCompressedFormat",
			bool.FalseString
		},
		{ "Assembly", "Microsoft.Ceres.UsageAnalytics.Analysis.MasterAnalysis, Microsoft.Ceres.UsageAnalytics.Analysis, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" },
		{
			"KeepAllFiles",
			bool.FalseString
		},
		{
			"EnableRecommendations",
			bool.TrueString
		},
		{
			"EnableCommonPostTasks",
			bool.TrueString
		},
		{
			"EnableStatistics",
			bool.TrueString
		},
		{ "SplitFactor", "0" },
		{
			"EventStoreLocation",
			string.Empty
		},
		{
			"OutputIndex",
			bool.TrueString
		},
		{
			"OutputReportDb",
			bool.TrueString
		},
		{ "MinUsersPerItem", "3" },
		{
			"UpdateRelationshipCache",
			bool.TrueString
		},
		{ "MinProfileSize", "3" },
		{ "MaxProfileSize", "500" },
		{ "ExpertCount", "200" },
		{ "RelationshipCount", "200" },
		{ "FadeFactor", "10" },
		{
			"UsageAnalyticsStartDate",
			string.Empty
		},
		{
			"UsageAnalyticsEndDate",
			string.Empty
		},
		{
			"ProcessingDate",
			string.Empty
		},
		{
			"EnableEventRate",
			bool.TrueString
		},
		{ "EventRateDays", "1" },
		{ "EventRatePseudoNumEvents", "1.4" },
		{ "EventRatePseudoObsPeriod", "2.6" },
		{ "EventRateDiffusionRate", "0.1" },
		{ "DeleteThreshold", "10" }
	};

	private static readonly string proc_MSS_SetAnalysisEngineConfigurationKey = "proc_MSS_SetAnalysisEngineConfigurationKey";

	private static readonly string proc_MSS_SetMissingAnalysisEngineConfigurationKey = "proc_MSS_SetMissingAnalysisEngineConfigurationKey";

	public static readonly string RemoveProcedures = DropProc(proc_MSS_SetAnalysisEngineConfigurationKey) + DropProc(proc_MSS_SetMissingAnalysisEngineConfigurationKey);

	public static readonly string SetAnalysisEngineConfigurationKeyProc = "\r\nCREATE PROCEDURE dbo." + SearchAdminUtils.GetTemporaryStoredProcedureName(proc_MSS_SetAnalysisEngineConfigurationKey) + "\r\n    @Analysis nvarchar(200),\r\n    @Key nvarchar(200),\r\n    @Value nvarchar(MAX),\r\n    @Hidden bit\r\nAS\r\nBEGIN\r\n    SET NOCOUNT ON\r\n    IF EXISTS(SELECT 1 FROM\r\n                dbo.MSSSearchAnalysisEngineConfiguration\r\n              WHERE\r\n                [Analysis] = @Analysis AND\r\n                [Key] = @Key\r\n              )\r\n        UPDATE\r\n            dbo.MSSSearchAnalysisEngineConfiguration\r\n        SET\r\n            Value = @Value,\r\n            ShadowValue = NULL,\r\n            Hidden = @Hidden\r\n        WHERE\r\n            [Analysis] = @Analysis AND\r\n            [Key] = @Key\r\n    ELSE\r\n        INSERT INTO\r\n            dbo.MSSSearchAnalysisEngineConfiguration\r\n        VALUES (\r\n            @Analysis,\r\n            @Key,\r\n            @Value,\r\n            NULL,\r\n            @Hidden\r\n        )\r\nEND\r\n";

	public static readonly string SetMissingAnalysisEngineConfigurationKeyProc = "\r\nCREATE PROCEDURE dbo." + SearchAdminUtils.GetTemporaryStoredProcedureName(proc_MSS_SetMissingAnalysisEngineConfigurationKey) + "\r\n    @Analysis nvarchar(200),\r\n    @Key nvarchar(200),\r\n    @Value nvarchar(MAX),\r\n    @Hidden bit\r\nAS\r\nBEGIN\r\n    SET NOCOUNT ON\r\n    IF NOT EXISTS(SELECT 1 FROM\r\n                dbo.MSSSearchAnalysisEngineConfiguration\r\n              WHERE\r\n                [Analysis] = @Analysis AND\r\n                [Key] = @Key\r\n              )\r\n        INSERT INTO\r\n            dbo.MSSSearchAnalysisEngineConfiguration\r\n        VALUES (\r\n            @Analysis,\r\n            @Key,\r\n            @Value,\r\n            NULL,\r\n            @Hidden\r\n        )\r\nEND\r\n";

	public void Install(SqlSession session)
	{
		ULS.SendTraceTag(2128070u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "OOTBAnalysisEngineConfiguration::Install - Enter");
		SqlSessionWrapper session2 = new SqlSessionWrapper(session);
		try
		{
			InstallTemporaryProcedures(session2);
			InstallKeys(session2, SearchAnalyticsName, SearchAnalyticsConfiguration, upgrade: false);
			InstallKeys(session2, SearchReportsName, SearchReportsConfiguration, upgrade: false);
			InstallKeys(session2, UsageAnalyticsName, UsageAnalyticsConfiguration, upgrade: false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2128071u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "OOTBAnalysisEngineConfiguration::Install - Failed to populate configuration: {0}", ex);
			throw;
		}
		finally
		{
			RemoveTemporaryProcedures(session2);
		}
		ULS.SendTraceTag(2128072u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "OOTBAnalysisEngineConfiguration::Install - Leave");
	}

	public void Upgrade(ISqlSession session)
	{
		ULS.SendTraceTag(2128073u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "OOTBAnalysisEngineConfiguration::Upgrade - Enter");
		SqlSessionWrapper session2 = new SqlSessionWrapper(session);
		try
		{
			InstallTemporaryProcedures(session2);
			InstallKeys(session2, SearchAnalyticsName, SearchAnalyticsConfiguration, upgrade: true);
			InstallKeys(session2, SearchReportsName, SearchReportsConfiguration, upgrade: true);
			InstallKeys(session2, UsageAnalyticsName, UsageAnalyticsConfiguration, upgrade: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2128074u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "OOTBAnalysisEngineConfiguration::Upgrade - Failed to upgrade configuration: {0}", ex);
			throw;
		}
		finally
		{
			RemoveTemporaryProcedures(session2);
		}
		ULS.SendTraceTag(2128075u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "OOTBAnalysisEngineConfiguration::Upgrade - Leave");
	}

	private static void InstallKeys(SqlSessionWrapper session, string analysisName, Dictionary<string, string> settings, bool upgrade)
	{
		string storedProcedureName = "dbo." + (upgrade ? proc_MSS_SetMissingAnalysisEngineConfigurationKey : proc_MSS_SetAnalysisEngineConfigurationKey);
		using SqlCommand sqlCommand = new SqlCommand(SearchAdminUtils.GetTemporaryStoredProcedureName(storedProcedureName));
		sqlCommand.CommandType = CommandType.StoredProcedure;
		foreach (KeyValuePair<string, string> setting in settings)
		{
			sqlCommand.Parameters.Clear();
			sqlCommand.Parameters.Add("@Analysis", SqlDbType.NVarChar, 200).Value = analysisName;
			sqlCommand.Parameters.Add("@Key", SqlDbType.NVarChar, 200).Value = setting.Key;
			sqlCommand.Parameters.Add("@Value", SqlDbType.NVarChar, -1).Value = setting.Value;
			sqlCommand.Parameters.Add("@Hidden", SqlDbType.Bit).Value = ((setting.Key == "Assembly") ? 1 : 0);
			session.ExecuteNonQuery(sqlCommand);
		}
	}

	private void InstallTemporaryProcedures(SqlSessionWrapper session)
	{
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = SetAnalysisEngineConfigurationKeyProc;
			session.ExecuteNonQuery(sqlCommand);
			sqlCommand.CommandText = SetMissingAnalysisEngineConfigurationKeyProc;
			session.ExecuteNonQuery(sqlCommand);
		}
		installedTemporaryProceedures = true;
	}

	private void RemoveTemporaryProcedures(SqlSessionWrapper session)
	{
		if (!installedTemporaryProceedures)
		{
			return;
		}
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = RemoveProcedures;
		session.ExecuteNonQuery(sqlCommand);
	}

	private static string DropProc(string name)
	{
		string temporaryStoredProcedureName = SearchAdminUtils.GetTemporaryStoredProcedureName(name);
		return "IF EXISTS (SELECT * FROM sysobjects WHERE name = '" + temporaryStoredProcedureName + "' AND type = 'P') DROP PROCEDURE dbo." + temporaryStoredProcedureName + Environment.NewLine;
	}
}
