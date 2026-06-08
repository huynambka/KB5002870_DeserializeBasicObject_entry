using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.22")]
internal class WidenBuildDependenciesTargetLeafName400 : SPContentDatabaseAction
{
	public override string Description => "Widen BuildDependencies TargetLeafName to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenBuildDependenciesTargetLeafName400();
}
