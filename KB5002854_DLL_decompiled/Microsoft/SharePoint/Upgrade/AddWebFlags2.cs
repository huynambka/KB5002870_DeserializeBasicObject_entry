using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.132.0")]
internal class AddWebFlags2 : SPContentDatabaseAction
{
	public override string Description => "Adds Flags2 column to AllWebs table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddWebFlags2();
}
