using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.30")]
internal class WidenNavNodesUrl400 : SPContentDatabaseAction
{
	public override string Description => "Widen NavNodes Url to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenNavNodesUrl400();
}
