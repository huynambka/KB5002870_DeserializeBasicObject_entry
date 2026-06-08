using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.20.0")]
internal class UpdateTVF_Sites_IdGEQ : SPContentDatabaseAction
{
	public override string Description => "UpdateTVF_Sites_IdGEQ";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.UpdateTVF_Sites_IdGEQ();
}
