using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.66.0")]
internal class AddAllSitesFlags2Action : SPContentDatabaseAction
{
	public override string Description => "Add Flags2 column to AllSites table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddAllSitesFlags2Column();
}
