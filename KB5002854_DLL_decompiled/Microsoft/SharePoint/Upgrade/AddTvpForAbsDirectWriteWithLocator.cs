using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.122.0")]
internal class AddTvpForAbsDirectWriteWithLocator : SPContentDatabaseAction
{
	public override string Description => "Adds a TVP to use with Abs direct write to write the AbsLocatorId";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDirectWriteAbsWithLocator();
}
