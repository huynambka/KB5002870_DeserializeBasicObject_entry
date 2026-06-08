using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.49.0")]
internal class CreateTableOwnersToDelete : SearchAdminDatabaseAction
{
	public override string Description => "Create OwnersToDelete table and corresponding constraint and index.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455632u, string.Format(CultureInfo.InvariantCulture, "CreateTableOwnersToDelete in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.CreateTableOwnersToDelete);
	}
}
