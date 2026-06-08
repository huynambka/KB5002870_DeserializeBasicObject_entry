using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.47.0")]
internal class AddTVFDSPagedForDrain : SPContentDatabaseAction
{
	public override string Description => "Add AddTVFDSPagedForDrain";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVFDSPagedForDrain();
}
