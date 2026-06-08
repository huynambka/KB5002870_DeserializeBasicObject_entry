using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.109.0")]
internal class AddActivitiesTables : SPContentDatabaseAction
{
	public override string Description => "Adds Activities table and supporting tables.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddActivitiesTables();
}
