using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.3.0")]
internal class CreateDiscoveryTables : SearchAdminDatabaseAction
{
	public override string Description => "Create Tables for Discovery";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455520u, string.Format(CultureInfo.InvariantCulture, "Create Tables for Discovery '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.CreateDiscoveryTables);
	}
}
