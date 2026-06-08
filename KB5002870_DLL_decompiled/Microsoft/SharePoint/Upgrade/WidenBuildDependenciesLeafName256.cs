using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.55.0")]
internal class WidenBuildDependenciesLeafName256 : SPContentDatabaseAction
{
	public override string Description => "Widen BuildDependencies LeafName to 256.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenBuildDependenciesLeafName256();
}
