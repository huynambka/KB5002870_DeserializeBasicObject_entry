using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.4")]
internal class WidenAllDocsDirName400 : SPContentDatabaseAction
{
	public override string Description => "Widen AllDocs DirName to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAllDocsDirName400();
}
