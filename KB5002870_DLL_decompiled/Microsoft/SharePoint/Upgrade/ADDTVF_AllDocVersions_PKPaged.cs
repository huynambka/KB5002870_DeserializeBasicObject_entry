using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.18.0")]
internal class ADDTVF_AllDocVersions_PKPaged : SPContentDatabaseAction
{
	public override string Description => "ADDTVF_AllDocVersions_PKPaged";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.ADDTVF_AllDocVersions_PKPaged();
}
