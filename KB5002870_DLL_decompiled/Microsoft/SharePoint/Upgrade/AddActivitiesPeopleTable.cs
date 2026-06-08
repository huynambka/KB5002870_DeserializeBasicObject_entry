using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.131.0")]
internal class AddActivitiesPeopleTable : SPContentDatabaseAction
{
	public override string Description => "Adds ActivitiesPeople table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddActivitiesPeopleTable();
}
