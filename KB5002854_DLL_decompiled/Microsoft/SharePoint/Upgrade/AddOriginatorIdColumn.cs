using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.77.0")]
internal class AddOriginatorIdColumn : SPContentDatabaseAction
{
	public override string Description => "Add OriginatorId column to AllDocs table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddOriginatorIdColumn();
}
