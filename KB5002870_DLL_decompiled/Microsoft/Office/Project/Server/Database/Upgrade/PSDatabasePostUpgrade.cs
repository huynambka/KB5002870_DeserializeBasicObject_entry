using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

public static class PSDatabasePostUpgrade
{
	private static void RefreshSqlObjects(IProjectServerSqlSession sqlSession)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Refresh database objects");
		try
		{
			SqlMetadataManager sqlMetadataManager = SqlMetadataManager.CreateInstance(sqlSession);
			sqlMetadataManager.Initialize();
			SPMonitoredScope val2 = new SPMonitoredScope("generating diff script");
			IEnumerable<string> refreshScriptLines;
			try
			{
				refreshScriptLines = sqlMetadataManager.GetRefreshScriptLines();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(4261380u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Verbose, "upgrade diff is {0}", string.Join(Environment.NewLine, refreshScriptLines));
			}
			sqlSession.MaxRecommendedCommandTextLength = 1048576;
			SPMonitoredScope val3 = new SPMonitoredScope("executing diff script");
			try
			{
				foreach (string batch in StatementBatchBuilder.GetBatches(refreshScriptLines, sqlSession.MaxRecommendedCommandTextLength, isDDL: true))
				{
					using StringReader textReader = new StringReader(batch);
					sqlSession.ExecuteScript(textReader);
				}
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void CreateRDBViews(IProjectServerSqlSession sqlSession)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("CreateRDBViews");
		try
		{
			using IProjectServerTransactionedSqlSession projectServerTransactionedSqlSession = sqlSession.GetTransactionedSqlSession("Generating Reporting Views");
			using SqlCommand sqlCommand = new SqlCommand();
			string text = "MSP_Epm_GenerateReportingViews";
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandTimeout = 1800;
			sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
			{
				DataStoreEnum.ReportingStore.GetSchemaName(projectServerTransactionedSqlSession),
				text
			});
			projectServerTransactionedSqlSession.ExecuteCommandNonQuery(sqlCommand);
			projectServerTransactionedSqlSession.CommitTransaction();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static void PostUpgrade(SPDatabase database)
	{
		DatabaseVersionManager.ClearCache();
		IProjectServerSqlSession sessionWithoutSiteAffinity = SqlSessionManager.GetSessionWithoutSiteAffinity(database.DatabaseConnectionString);
		RefreshSqlObjects(sessionWithoutSiteAffinity);
		CreateRDBViews(sessionWithoutSiteAffinity);
		DatabasePermissionsManager.EnsureDatabaseRoles(sessionWithoutSiteAffinity);
		SPContentDatabase val = (SPContentDatabase)(object)((database is SPContentDatabase) ? database : null);
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null && PsiServiceApplication.TryGetProjectServiceApp(val.WebApplication, out var psiApp))
		{
			psiApp.GrantPermissionsToProjectSchemaInContentDatabase(val);
		}
		DatabaseVersionManager.ClearCache();
	}
}
