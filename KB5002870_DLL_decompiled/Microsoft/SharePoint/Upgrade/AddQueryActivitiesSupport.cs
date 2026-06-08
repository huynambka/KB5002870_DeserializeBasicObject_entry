using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.145.0")]
internal class AddQueryActivitiesSupport : SPContentDatabaseAction
{
	public override string Description => "Add support for querying activities.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.QueryActivities();
}
