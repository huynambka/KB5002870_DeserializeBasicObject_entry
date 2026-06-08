using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.28.0")]
internal class EnableQuerySuggestionsUserPreferences : SearchAdminDatabaseAction
{
	public override string Description => "Add query suggestion columns to user preferences table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455581u, string.Format(CultureInfo.InvariantCulture, "Add query suggestion columns to user preferences table '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.EnableQuerySuggestionsPreferences);
	}
}
