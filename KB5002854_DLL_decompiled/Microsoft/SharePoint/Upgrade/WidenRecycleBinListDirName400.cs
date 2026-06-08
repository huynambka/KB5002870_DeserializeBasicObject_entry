using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.34")]
internal class WidenRecycleBinListDirName400 : SPContentDatabaseAction
{
	public override string Description => "Widen RecycleBin ListDirName to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenRecycleBinListDirName400();
}
