using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.59.0")]
internal class AddLinkData256LeafTVP : SPContentDatabaseAction
{
	public override string Description => "Widen URL columns in tvpLinkData.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddLinkData256LeafTVP();
}
