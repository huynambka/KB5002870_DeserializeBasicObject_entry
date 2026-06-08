using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.67.0")]
internal class AddFilteredIndexForNotDrainedBlobs : SPContentDatabaseAction
{
	public override string Description => "Add ABS support for Docstreams table, Add filtered Index to get the not drained blobs. ";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDocStreamsAddNonDrainedIndex();
}
