using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("15.0.11.0")]
internal class TaxonomyDatabaseAction_15_0_11_0 : TaxonomyDatabaseAction
{
	public override string Description => "This upgrade updates ECMChangeLog and ECMTermProperty tables.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(6842329u, "Updating ECMTerm and ECMChangeLog and ECMTermProperty tables.");
		((SPDatabaseAction)this).ExecuteSql("\r\nIF  EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[ECMChangeLog]') AND name = N'IX_ECMChangeLog_Time')\r\nDROP INDEX [IX_ECMChangeLog_Time] ON [dbo].[ECMChangeLog] \r\nGO\r\n\r\nIF  EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[ECMChangeLog]') AND name = N'IX_ECMChangeLog_Partition')\r\nDROP INDEX [IX_ECMChangeLog_Partition] ON [dbo].[ECMChangeLog] \r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sysobjects WHERE id = object_id(N'[dbo].[' + N'trigger_ECM_OnUpdateProperty' + N']') AND OBJECTPROPERTY(id, N'IsTrigger') = 1) DROP TRIGGER [dbo].[trigger_ECM_OnUpdateProperty]\r\nGO\r\n\r\nUPDATE ECMTermProperty\r\nSET PropertyValue = ''\r\nWHERE PropertyValue IS NULL\r\n\r\nIF EXISTS (SELECT 1 FROM sys.columns \r\nWHERE name='PropertyValue'\r\nAND object_id = OBJECT_ID('dbo.ECMTermProperty')\r\nAND is_nullable = 1)\r\nBEGIN\r\nALTER TABLE dbo.ECMTermProperty ALTER COLUMN PropertyValue nvarchar(max) not null\r\nEND\r\n\r\n");
		((SPAction)this).Log.InfoTag(6842330u, "Updated ECMTerm and ECMChangeLog and ECMTermProperty tables.");
	}
}
