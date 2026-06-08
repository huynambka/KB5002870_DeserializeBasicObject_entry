using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.155.0")]
internal class AddSiteSharingPropertiessAction : SPContentDatabaseAction
{
	public override string Description => "Add sharing properties column to AllSites table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddSiteSharingProperties();
}
