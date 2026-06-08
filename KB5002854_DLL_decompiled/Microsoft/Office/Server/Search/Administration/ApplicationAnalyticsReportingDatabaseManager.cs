using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class ApplicationAnalyticsReportingDatabaseManager : DatabaseManager
{
	internal const string SearchDatabaseScriptName = "AnalyticsReportingDB.sql";

	protected override string DatabaseScript => "AnalyticsReportingDB.sql";

	public ApplicationAnalyticsReportingDatabaseManager(SqlSession sqlSession)
		: base(sqlSession)
	{
	}

	internal override void Install()
	{
		ULS.SendTraceTag(1835693107u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ApplicationAnalyticsReportingDatabaseManager::Install - Enter");
		if (!base.NeedsRestore)
		{
			ULS.SendTraceTag(1835693108u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Executing database script '{0}' in the Analytics Reporting database.", "AnalyticsReportingDB.sql");
			InstallSqlSchemaFromResource("AnalyticsReportingDB.sql");
			InstallOOBData();
			TurkishIFixup.FixupSearchAnalyticsReportingDatabase(base.SqlSession);
		}
		ULS.SendTraceTag(1835693109u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ApplicationAnalyticsReportingDatabaseManager::Install - Leave");
	}

	internal override void InstallOOBData()
	{
		ULS.SendTraceTag(1835693110u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ApplicationAnalyticsReportingDatabaseManager::InstallOOBData - Enter");
		InstallCurrentBuildVersionIntoMSSConfiguration();
		ULS.SendTraceTag(1835693111u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ApplicationAnalyticsReportingDatabaseManager::InstallOOBData - Leave");
	}
}
