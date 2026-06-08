using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.14.0")]
internal class UpgradeRelevanceModel15 : SearchAdminDatabaseAction
{
	public override string Description => "UpgradeRelevanceModel15";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455558u, string.Format(CultureInfo.InvariantCulture, "UpgradeRelevanceModel15 in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.RelevanceUpgrade15Script);
	}
}
