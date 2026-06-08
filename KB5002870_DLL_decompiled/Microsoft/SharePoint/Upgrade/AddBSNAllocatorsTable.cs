using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.126.0")]
internal class AddBSNAllocatorsTable : SPContentDatabaseAction
{
	public override string Description => "Add BSNAllocators table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddBSNAllocatorsTable();
}
