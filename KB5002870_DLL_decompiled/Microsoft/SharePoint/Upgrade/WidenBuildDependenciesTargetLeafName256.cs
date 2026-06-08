using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.56.0")]
internal class WidenBuildDependenciesTargetLeafName256 : SPContentDatabaseAction
{
	public override string Description => "Widen BuildDependencies TargetLeafName to 256.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenBuildDependenciesTargetLeafName256();
}
