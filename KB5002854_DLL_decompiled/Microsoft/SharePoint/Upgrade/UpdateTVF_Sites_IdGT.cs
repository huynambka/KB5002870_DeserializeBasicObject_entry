using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.30.0")]
internal class UpdateTVF_Sites_IdGT : SPContentDatabaseAction
{
	public override string Description => "Update TVF_Sites_IdGT";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.UpdateTVF_Sites_IdGT();
}
