using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.6.0")]
internal class AddDependenciesDependantIdIndex : SPConfigurationDatabaseAction
{
	public override string Description => "Add index to support the config collection cache";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPConfigDBSqlSchemaUpgradeActions.AddDependenciesDependantIdIndex();
}
