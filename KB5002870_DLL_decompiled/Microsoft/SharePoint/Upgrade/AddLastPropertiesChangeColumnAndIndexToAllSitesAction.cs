using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.104.0")]
internal class AddLastPropertiesChangeColumnAndIndexToAllSitesAction : SPContentDatabaseAction
{
	public override string Description => "Add LastPropertiesChange column and index to AllSites table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddLastPropertiesChangeColumnAndIndexToAllSites();
}
