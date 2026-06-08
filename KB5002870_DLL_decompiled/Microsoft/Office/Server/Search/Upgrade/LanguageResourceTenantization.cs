using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.5.0")]
internal class LanguageResourceTenantization : SearchAdminDatabaseAction
{
	public override string Description => "Add tenant ID to the language resources";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455522u, string.Format(CultureInfo.InvariantCulture, "Add tenant Id to the language resources on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.LanguageResourcesTenantization);
	}
}
