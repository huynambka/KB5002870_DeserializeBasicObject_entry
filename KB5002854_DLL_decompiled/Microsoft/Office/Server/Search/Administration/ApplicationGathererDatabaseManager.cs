using System.Runtime.InteropServices;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("F01F31DA-1CD3-4B0D-AE9F-445A4B7F6D8A")]
internal sealed class ApplicationGathererDatabaseManager : DatabaseManager
{
	internal const string SearchDatabaseScriptName = "SearchGathererDB.sql";

	private static string TemporaryOOBBootstrappingScript = "\r\n    TRUNCATE TABLE dbo.MSSRowOrdinal\r\nGO\r\n    set NoCount on\r\n\r\n    create table #MSSRowOrdinalTmp ( id int )\r\n\r\n    declare @id int\r\n    set @id = 1\r\n    while @id <=50000\r\n    begin\r\n      insert into #MSSRowOrdinalTmp\r\n      values(@id)\r\n      set @id = @id + 1\r\n    end\r\n  \r\n    insert into MSSRowOrdinal\r\n    select id from #MSSRowOrdinalTmp\r\n\r\n    drop table #MSSRowOrdinalTmp\r\n\r\n    set NoCount off\r\nGO\r\n        ";

	protected override string DatabaseScript => "SearchGathererDB.sql";

	public ApplicationGathererDatabaseManager(SqlSession sqlSession)
		: base(sqlSession)
	{
	}

	internal override void Install()
	{
		ULS.SendTraceTag(1684681592u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ApplicationGathererDatabaseManager::Install - Enter");
		ULS.SendTraceTag(1684681593u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Executing database script '{0}' in the Search gatherer database.", "SearchGathererDB.sql");
		InstallSqlSchemaFromResource("SearchGathererDB.sql");
		if (!base.NeedsRestore)
		{
			InstallOOBData();
			TurkishIFixup.FixupSearchGathererDatabase(base.SqlSession);
		}
		ULS.SendTraceTag(1684681594u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ApplicationGathererDatabaseManager::Install - Leave");
	}

	internal override void InstallOOBData()
	{
		ULS.SendTraceTag(1684681776u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ApplicationGathererDatabaseManager::InstallOOBData - Enter");
		ULS.SendTraceTag(1684681777u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Bootstrapping the Search gatherer database with (partially localized) content");
		InstallCurrentBuildVersionIntoMSSConfiguration();
		Install(TemporaryOOBBootstrappingScript);
		ULS.SendTraceTag(1684681778u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ApplicationGathererDatabaseManager::InstallOOBData - Leave");
	}
}
