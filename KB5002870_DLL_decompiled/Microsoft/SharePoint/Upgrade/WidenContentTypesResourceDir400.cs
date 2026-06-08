using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.23")]
internal class WidenContentTypesResourceDir400 : SPContentDatabaseAction
{
	public override string Description => "Widen ContentTypes ResourceDir to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenContentTypesResourceDir400();
}
