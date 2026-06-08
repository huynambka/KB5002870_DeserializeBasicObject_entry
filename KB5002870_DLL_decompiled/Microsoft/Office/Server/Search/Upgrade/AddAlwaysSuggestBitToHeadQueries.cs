using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.151.0")]
internal class AddAlwaysSuggestBitToHeadQueries : SearchAdminDatabaseAction
{
	public override string Description => "AddAlwaysSuggestBitToHeadQueries";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457607u, string.Format(CultureInfo.InvariantCulture, "AddAlwaysSuggestBitToHeadQueries in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddAlwaysSuggestBitToHeadQueries);
	}
}
