using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.95.0")]
internal class AddABSLocatorIdToTables : SPContentDatabaseAction
{
	public override string Description => "Add the ABSLocatorId to the DocStreams and DeletedAbsBlob Table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddABSLoctorIdToTables();
}
