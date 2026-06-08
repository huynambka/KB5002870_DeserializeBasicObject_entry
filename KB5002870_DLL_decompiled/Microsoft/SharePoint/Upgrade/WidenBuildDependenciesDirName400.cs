using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.19")]
internal class WidenBuildDependenciesDirName400 : SPContentDatabaseAction
{
	public override string Description => "Widen BuildDependencies DirName to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenBuildDependenciesDirName400();
}
