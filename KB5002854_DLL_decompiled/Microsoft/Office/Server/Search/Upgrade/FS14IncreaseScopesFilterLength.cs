using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.44.0")]
internal class FS14IncreaseScopesFilterLength : SearchAdminDatabaseAction
{
	public override string Description => "FS14 Increase Scopes Filter Length";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455628u, string.Format(CultureInfo.InvariantCulture, "FS14IncreaseScopesFilterLength changes on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.FS14IncreaseScopesFilterLength);
	}
}
