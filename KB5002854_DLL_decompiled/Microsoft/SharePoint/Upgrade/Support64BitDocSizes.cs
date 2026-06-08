using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.52.0")]
internal class Support64BitDocSizes : SPContentDatabaseAction
{
	public override string Description => "Support 64-bit AllDocs Size";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDocsSizeWrite();
}
