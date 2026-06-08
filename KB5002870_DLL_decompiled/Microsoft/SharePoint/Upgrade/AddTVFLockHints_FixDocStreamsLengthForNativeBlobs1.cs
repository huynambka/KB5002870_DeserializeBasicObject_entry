using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.9.0")]
internal class AddTVFLockHints_FixDocStreamsLengthForNativeBlobs1 : SPContentDatabaseAction
{
	public override string Description => "Add TVF LockHints.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVF_AllDocVersions_ALL();
}
