using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.31")]
internal class WidenPermsScopeUrl400 : SPContentDatabaseAction
{
	public override string Description => "Widen Perms ScopeUrl to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenPermsScopeUrl400();
}
