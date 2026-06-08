using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.60.0")]
internal class AddLastItemModified256LeafTVP : SPContentDatabaseAction
{
	public override string Description => "Widen URL columns in tvpLastItemModified.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddLastItemModified256LeafTVP();
}
