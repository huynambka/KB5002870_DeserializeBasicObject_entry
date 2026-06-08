using System.Runtime.InteropServices;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("7F3DA0C2-ED47-4101-B435-A96380AEA4A6")]
internal sealed class ApplicationLinksDatabaseManager : DatabaseManager
{
	internal const string SearchDatabaseScriptName = "SearchLinksDB.sql";

	protected override string DatabaseScript => "SearchLinksDB.sql";

	public ApplicationLinksDatabaseManager(SqlSession sqlSession)
		: base(sqlSession)
	{
	}

	internal override void Install()
	{
		ULS.SendTraceTag(1835693112u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ApplicationLinksDatabaseManager::Install - Enter");
		ULS.SendTraceTag(1835693113u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Executing database script '{0}' in the Search Links database.", "SearchLinksDB.sql");
		InstallSqlSchemaFromResource("SearchLinksDB.sql");
		if (!base.NeedsRestore)
		{
			InstallOOBData();
			TurkishIFixup.FixupSearchLinksDatabase(base.SqlSession);
		}
		ULS.SendTraceTag(1835693360u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ApplicationLinksDatabaseManager::Install - Leave");
	}

	internal override void InstallOOBData()
	{
		ULS.SendTraceTag(1835693361u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ApplicationLinksDatabaseManager::InstallOOBData - Enter");
		ULS.SendTraceTag(1835693362u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Bootstrapping the Search Links database with (partially localized) content");
		InstallCurrentBuildVersionIntoMSSConfiguration();
		ULS.SendTraceTag(1835693363u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ApplicationLinksDatabaseManager::InstallOOBData - Leave");
	}
}
