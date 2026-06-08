using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.153.0")]
internal class EnsureSizeForQuotaTVPAction : SPContentDatabaseAction
{
	public override string Description => "Ensures tvpSizeForQuota is added.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddSizeForQuotaTVP(updateIfExisting: true);
}
