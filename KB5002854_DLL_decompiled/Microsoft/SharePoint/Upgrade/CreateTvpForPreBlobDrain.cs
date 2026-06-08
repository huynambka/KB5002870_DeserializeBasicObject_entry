using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.106.0")]
internal class CreateTvpForPreBlobDrain : SPContentDatabaseAction
{
	public override string Description => "Add TVP for Pre blob drain feature";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.CreateTvpForPreBlobDrain();
}
