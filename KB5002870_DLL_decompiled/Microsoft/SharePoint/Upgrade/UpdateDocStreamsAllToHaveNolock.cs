using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.137.0")]
internal class UpdateDocStreamsAllToHaveNolock : SPContentDatabaseAction
{
	public override string Description => "Add a nolock tvf for docstreams all";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.UpdateTVF_DocStreams_All();
}
