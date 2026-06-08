using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.130.0")]
internal class AddAbsStreamDataWithValidation : SPContentDatabaseAction
{
	public override string Description => "Add TVP to make it so blob drain validates before put.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddAbsStreamDataWithValidation();
}
