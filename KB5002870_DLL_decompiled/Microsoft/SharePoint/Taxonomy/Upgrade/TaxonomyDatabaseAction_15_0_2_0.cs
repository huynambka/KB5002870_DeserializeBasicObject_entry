using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("15.0.2.0")]
internal class TaxonomyDatabaseAction_15_0_2_0 : TaxonomyDatabaseAction
{
	public override string Description => "This upgrade updates the ECMTermProperty table.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(6842314u, "Updating ECMTermProperty table.");
		((SPDatabaseAction)this).ExecuteSql("\r\nIF NOT EXISTS (SELECT TOP 1 column_id FROM sys.columns WHERE object_id = object_id(N'[dbo].[ECMTermProperty]') AND name= N'TermSetId')\r\nBEGIN\r\nALTER TABLE [dbo].[ECMTermProperty]\r\nADD TermSetId int NOT NULL DEFAULT 0\r\nEND\r\n\r\nIF  EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[ECMTermProperty]') AND name = N'IX_ECMTermProperty_PartitionIdTermIdPropertyName')\r\nALTER TABLE [dbo].[ECMTermProperty] DROP CONSTRAINT [IX_ECMTermProperty_PartitionIdTermIdPropertyName]\r\nGO\r\n");
		((SPAction)this).Log.InfoTag(6842315u, "Updated ECMTermProperty table.");
	}
}
