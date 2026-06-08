namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.102.0")]
internal class AddDefaultValueForAbsLocator : SPContentDatabaseAction
{
	public override string Description => "Add Default Value for AbsLocator in DocStreams";

	public override void Upgrade()
	{
		string sqlscript = "\r\n            -- IF a default value constraint does not currently exist for this column\r\n            IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE default_object_id != 0 AND OBJECT_NAME(object_id) = 'DocStreams' AND name = 'ABSLocatorId')\r\n            BEGIN\r\n                -- In our other code, we don't name the constraint, so we will do the same behavior.\r\n                ALTER TABLE [dbo].[DocStreams] ADD  DEFAULT ('') FOR [ABSLocatorID]\r\n            END";
		ExecuteDataDefinitionMethod(SqlSession, sqlscript);
	}
}
