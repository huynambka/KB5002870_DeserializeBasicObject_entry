using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.40.0")]
internal class AddSprocAddSprocGetPopularQueries : SearchSettingsDatabaseAction
{
	public override string Description => "Add stored procedure proc_MSS_GetPopularQueries and proc_MSS_GetPopularQueriesWithMaxDop";

	public override void Upgrade()
	{
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddSprocGetPopularQueries);
	}
}
