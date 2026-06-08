using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.18")]
internal class WidenAuditDataDocLocation400 : SPContentDatabaseAction
{
	public override string Description => "Widen AuditData DocLocation to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAuditDataDocLocation400();
}
