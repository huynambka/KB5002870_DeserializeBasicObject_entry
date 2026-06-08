using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.6.0")]
internal class AddNonClusteredSchemaIndexes : SearchAdminDatabaseAction
{
	public override string Description => "Add indexes for SchemaId on MSSTenant and MSSSiteCollection";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(4323169u, string.Format(CultureInfo.InvariantCulture, "Add indexes for SchemaId on MSSTenant and MSSSiteCollection in database {0}.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddSchemaIndexes);
	}
}
