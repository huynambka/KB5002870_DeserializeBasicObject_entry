using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.150.0")]
internal class AddTVPDocComments : SPContentDatabaseAction
{
	public override string Description => "Add tvpDocComments.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVPDocComments();
}
