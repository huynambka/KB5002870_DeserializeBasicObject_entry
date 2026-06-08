using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.75.0")]
internal class AddQueryConfigIndexes : SearchAdminDatabaseAction
{
	public override string Description => "Add some indexes to queryt config tables";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455686u, string.Format(CultureInfo.InvariantCulture, "Add some indexes to queryt config tables in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.AddQueryConfigIndexes);
	}
}
