using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.7")]
internal class WidenAllDocsWelcomePageUrl400 : SPContentDatabaseAction
{
	public override string Description => "Widen AllDocs WelcomePageUrl to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAllDocsWelcomePageUrl400();
}
