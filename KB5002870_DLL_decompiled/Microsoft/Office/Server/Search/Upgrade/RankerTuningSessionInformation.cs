using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.126.0")]
internal class RankerTuningSessionInformation : SearchAdminDatabaseAction
{
	public override string Description => "Ranker tuning session information";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455764u, string.Format(CultureInfo.InvariantCulture, "Ranker tuning session information in Admin DB '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.SchemaUpgradeForRankerTuning3);
	}
}
