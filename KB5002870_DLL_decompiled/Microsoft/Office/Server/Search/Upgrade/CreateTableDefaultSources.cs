using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.51.0")]
internal class CreateTableDefaultSources : SearchAdminDatabaseAction
{
	public override string Description => "Create DefaultSources table and corresponding constraint and index.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455634u, string.Format(CultureInfo.InvariantCulture, "CreateTableDefaultSources in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.CreateTableDefaultSources);
	}
}
