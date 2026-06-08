using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.79.0")]
internal class AddSizeForQuotaTVPAction : SPContentDatabaseAction
{
	public override string Description => "Adds tvpSizeForQuota.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddSizeForQuotaTVP();
}
