using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.139.0")]
internal class AddCommentsTable : SPContentDatabaseAction
{
	public override string Description => "Add Comments table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddCommentsTableAndDependencies();
}
