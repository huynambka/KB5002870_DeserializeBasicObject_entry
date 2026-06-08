using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.122.0")]
internal class ChangeResultSourceNameColumnSize : SearchAdminDatabaseAction
{
	public override string Description => "Reduce the size of Name column in MSSSources table to 64";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455760u, string.Format(CultureInfo.InvariantCulture, "Reduce the size of Name column in MSSSources table to 64 in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.ChangeNameColumnSizeForResultSources);
	}
}
