using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.25.0")]
internal class AddABSSupportAddTVF : SPContentDatabaseAction
{
	public override string Description => "Add ABS support for Docstreams table, Add TVF ";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVF_DocStreams_SiteIdABSId();
}
