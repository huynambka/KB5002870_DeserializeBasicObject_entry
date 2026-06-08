using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.99")]
internal class WidenWelcomeNamesLeafName400 : SPContentDatabaseAction
{
	public override string Description => "Widen WelcomeNames LeafName to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenWelcomeNamesLeafName400();
}
