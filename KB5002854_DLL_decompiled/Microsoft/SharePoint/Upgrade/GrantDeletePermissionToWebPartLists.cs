namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.35.0")]
internal class GrantDeletePermissionToWebPartLists : SPContentDatabaseAction
{
	public override string Description => "Grant DELETE permission to SPDataAccess role on WebPartLists.";

	public override void Upgrade()
	{
		string sqlscript = "GRANT DELETE ON [dbo].[WebPartLists] TO [SPDataAccess]";
		ExecuteDataDefinitionMethod(SqlSession, sqlscript);
	}
}
