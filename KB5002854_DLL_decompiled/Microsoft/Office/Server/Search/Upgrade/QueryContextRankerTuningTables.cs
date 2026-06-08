using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.76.0")]
internal class QueryContextRankerTuningTables : SearchAdminDatabaseAction
{
	public override string Description => "Add QueryContext tables for Ranker Tuning";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455687u, string.Format(CultureInfo.InvariantCulture, "Add QueryContext tables for Ranker Tuning in Admin DB '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.SchemaUpgradeForRankerTuning1);
	}
}
