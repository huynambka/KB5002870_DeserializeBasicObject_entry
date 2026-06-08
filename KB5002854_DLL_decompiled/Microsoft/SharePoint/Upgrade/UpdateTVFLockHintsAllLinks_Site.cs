using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.11.0")]
internal class UpdateTVFLockHintsAllLinks_Site : SPContentDatabaseAction
{
	public override string Description => "Update TVF LockHints for AllLinks_Site.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.UpdateTVF_AllLinks_Site();
}
