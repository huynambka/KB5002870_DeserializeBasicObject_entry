using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.16")]
internal class WidenAllWebsMasterUrl400 : SPContentDatabaseAction
{
	public override string Description => "Widen AllWebs MasterUrl to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAllWebsMasterUrl400();
}
