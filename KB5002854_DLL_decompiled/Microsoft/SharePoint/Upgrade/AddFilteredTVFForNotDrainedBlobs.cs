using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.68.0")]
internal class AddFilteredTVFForNotDrainedBlobs : SPContentDatabaseAction
{
	public override string Description => "Add ABS support for Docstreams table, Add TVF to get not drained blobs ";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVF_DocStreams_NotDrainedCIForDrain();
}
