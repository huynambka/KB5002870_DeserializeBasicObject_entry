using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.154.0")]
internal class FixQuerySuggestionSessionOwnersIndex : SearchAdminDatabaseAction
{
	public override string Description => "Fix query suggestion owner index to be non-unique";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457610u, string.Format(CultureInfo.InvariantCulture, "Fix query suggestion owner index to be non-unique in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.FixQuerySuggestionSessionOwnersIndex);
	}
}
