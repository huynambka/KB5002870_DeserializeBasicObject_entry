using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.8.0")]
internal class UpdateTVFLockHints_FixDocStreamsLengthForNativeBlobs1 : SPContentDatabaseAction
{
	public override string Description => "Update TVF LockHints.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.UpdateTVF_AllDocs_ALL();
}
