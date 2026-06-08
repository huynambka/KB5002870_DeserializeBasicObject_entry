using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.20")]
internal class WidenBuildDependenciesLeafName400 : SPContentDatabaseAction
{
	public override string Description => "Widen BuildDependencies LeafName to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenBuildDependenciesLeafName400();
}
