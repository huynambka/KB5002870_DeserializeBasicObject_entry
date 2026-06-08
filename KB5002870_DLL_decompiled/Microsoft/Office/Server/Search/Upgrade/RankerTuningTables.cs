using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.19.0")]
internal class RankerTuningTables : SearchAdminDatabaseAction
{
	public override string Description => "Create tables required for Ranker Tuning";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455562u, string.Format(CultureInfo.InvariantCulture, "Create tables required for Ranker Tuning in Admin DB '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.CreateRankerTuningTables);
	}
}
