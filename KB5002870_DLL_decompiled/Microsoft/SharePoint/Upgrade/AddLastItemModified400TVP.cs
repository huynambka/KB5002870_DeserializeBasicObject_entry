using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.1")]
internal class AddLastItemModified400TVP : SPContentDatabaseAction
{
	public override string Description => "Widen last item modified TVP to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddLastItemModified400TVP();
}
