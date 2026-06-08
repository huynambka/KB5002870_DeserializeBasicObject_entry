using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.21")]
internal class WidenBuildDependenciesTargetDirName400 : SPContentDatabaseAction
{
	public override string Description => "Widen BuildDependencies TargetDirName to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenBuildDependenciesTargetDirName400();
}
