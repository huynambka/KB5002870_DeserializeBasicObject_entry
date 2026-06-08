using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.32.0")]
internal class EnableQuerySuggestionsTenantSettings : SearchAdminDatabaseAction
{
	public override string Description => "Add query suggestion table for per tenant settings";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455587u, string.Format(CultureInfo.InvariantCulture, "Add query suggestion table for per-tenant settings '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.EnableQuerySuggestionsTenantSettings);
	}
}
