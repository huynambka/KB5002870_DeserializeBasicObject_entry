using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.16.0")]
internal class AddTVF_AllSites_All : SPContentDatabaseAction
{
	public override string Description => "Add TVF AllSites_All.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVF_AllSites_All();
}
