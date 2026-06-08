using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Database;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Administration;

internal static class ProjectDatabaseConfiguration
{
	private const int ExecuteProvisioningSqlStatementTimeout = 1200;

	internal static void Populate(IProjectDataStorage projectDataStorage, int lcid, Guid siteId)
	{
		IProjectServerSqlSession session = SqlSessionManager.GetSession(projectDataStorage, siteId, DatabaseAccessLevel.Admin);
		using IProjectServerTransactionedSqlSession projectServerTransactionedSqlSession = session.GetTransactionedSqlSession("instance population");
		EnsureLocaleSupport(projectServerTransactionedSqlSession, lcid);
		ExecuteScript(projectServerTransactionedSqlSession, ProjectDatabaseSqlScript.GetPopulateScript(), delegate(SqlCommand command)
		{
			command.Parameters.Add(new System.Data.SqlClient.SqlParameter("@lcid", lcid));
		});
		projectServerTransactionedSqlSession.CommitTransaction();
	}

	private static void EnsureLocaleSupport(IProjectServerSqlSession session, int lcid)
	{
		ULS.SendTraceTag(4801987u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "EnsureLocaleSupport starting for lcid {0}, database {1}", lcid, session.ConnectionStringForLogging);
		DataSet dataSet = session.ExecuteStoredProcedureDataSet(DataStoreEnum.PublishedStore.GetSchemaName(session) + ".MSP_ReadInstalledLanguages");
		if (dataSet.Tables[0].Rows.OfType<DataRow>().Any((DataRow dr) => dr.Field<int>("WLANG_LCID") == lcid))
		{
			ULS.SendTraceTag(4801988u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "EnsureLocaleSupport skipping lcid {0}, database {1} - it is already installed in the database", lcid, session.ConnectionStringForLogging);
			return;
		}
		DBLocalizedStrings.UpdateLocalizedStringsInDatabase(session, lcid);
		ExecuteScript(session, ProjectDatabaseSqlScript.GetLocalizedDataScript(), delegate(SqlCommand command)
		{
			command.Parameters.Add(new System.Data.SqlClient.SqlParameter("@lcid", lcid));
		});
		DBLocalizedStrings.UpdateLocalizedSqlData(session, lcid);
		ULS.SendTraceTag(4801989u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "EnsureLocaleSupport finished installing lcid {0}, database {1}", lcid, session.ConnectionStringForLogging);
	}

	internal static void ProvisionDatabasesMUI(IProjectDataStorage projectDataStorage, int lcid)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "ProjectSite.ProvisionDatabasesMUI (lcid = {0}).", new object[1] { lcid }));
		try
		{
			IProjectServerSqlSession sessionWithoutSiteAffinity = SqlSessionManager.GetSessionWithoutSiteAffinity(projectDataStorage, DatabaseAccessLevel.Admin);
			using IProjectServerTransactionedSqlSession projectServerTransactionedSqlSession = sessionWithoutSiteAffinity.GetTransactionedSqlSession("Language provisioning");
			EnsureLocaleSupport(projectServerTransactionedSqlSession, lcid);
			projectServerTransactionedSqlSession.CommitTransaction();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void ExecuteScript(IProjectServerSqlSession session, ProjectDatabaseSqlScript script, Action<SqlCommand> onPreExecute = null)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Executing Sql Script " + script.Name);
		try
		{
			foreach (string batch in StatementBatchBuilder.GetBatches(script.Lines, session.MaxRecommendedCommandTextLength, script.IsDDL))
			{
				using SqlCommand sqlCommand = new SqlCommand(batch);
				try
				{
					sqlCommand.CommandTimeout = 1200;
					onPreExecute?.Invoke(sqlCommand);
					session.ExecuteCommandNonQuery(sqlCommand);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2359513u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, "Exception provisioning project server database.{0}Exception: {1}{0}Sql Command: {2}", Environment.NewLine, ex, batch);
					throw;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
