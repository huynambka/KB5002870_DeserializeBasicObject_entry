using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.63.0")]
internal class AddNextBSNAllocated : SPContentDatabaseAction
{
	public override string Description => "AddNextBSNAllocated.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddNextBSNAllocated();
}
