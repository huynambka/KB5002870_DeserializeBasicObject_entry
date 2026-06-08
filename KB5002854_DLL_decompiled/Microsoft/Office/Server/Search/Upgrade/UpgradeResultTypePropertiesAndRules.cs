using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.131.0")]
internal class UpgradeResultTypePropertiesAndRules : SearchAdminDatabaseAction
{
	public override string Description => "Updates the default display properties and rules for out-of-box result types.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455769u, string.Format(CultureInfo.InvariantCulture, "Updates the default display properties and rules for out-of-box result types in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateResultTypeDisplayPropertiesAndRules);
	}
}
