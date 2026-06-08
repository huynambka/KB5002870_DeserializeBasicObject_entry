using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.51.0")]
internal class Support64BitDocVersionSizes : SPContentDatabaseAction
{
	public override string Description => "Support 64-bit AllDocVersions Size";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDocVersionsSizeWrite();
}
