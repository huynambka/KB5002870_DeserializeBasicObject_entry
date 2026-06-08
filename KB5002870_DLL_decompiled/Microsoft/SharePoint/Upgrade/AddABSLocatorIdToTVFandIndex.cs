using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.96.0")]
internal class AddABSLocatorIdToTVFandIndex : SPContentDatabaseAction
{
	public override string Description => "Add the ABSLocatorId to TVFs ,TVP, and indexes";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddABSLocatorIdToTVFandIndex();
}
