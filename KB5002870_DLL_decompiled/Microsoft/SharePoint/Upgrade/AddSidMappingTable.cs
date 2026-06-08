using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.113.0")]
internal class AddSidMappingTable : SPContentDatabaseAction
{
	public override string Description => "Add SidMapping table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddSidMappingTable();
}
