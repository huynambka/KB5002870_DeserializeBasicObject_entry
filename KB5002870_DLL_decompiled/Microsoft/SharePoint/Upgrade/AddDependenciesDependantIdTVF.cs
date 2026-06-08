using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.7.0")]
internal class AddDependenciesDependantIdTVF : SPConfigurationDatabaseAction
{
	public override string Description => "Add TVF to support the config collection cache";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPConfigDBSqlSchemaUpgradeActions.AddDependenciesDependantIdTVF();
}
