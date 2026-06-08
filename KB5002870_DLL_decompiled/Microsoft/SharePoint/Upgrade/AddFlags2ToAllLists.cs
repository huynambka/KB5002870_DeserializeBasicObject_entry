using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.48.0")]
internal class AddFlags2ToAllLists : SPContentDatabaseAction
{
	public override string Description => "Add tp_Flags2 column to AllSites.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddFlags2ToAllLists();
}
