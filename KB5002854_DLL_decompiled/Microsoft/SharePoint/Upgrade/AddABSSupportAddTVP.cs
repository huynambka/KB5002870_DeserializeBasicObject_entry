using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.27.0")]
internal class AddABSSupportAddTVP : SPContentDatabaseAction
{
	public override string Description => "Add TVP for drain for ABS";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDocStreamsContentTVP();
}
