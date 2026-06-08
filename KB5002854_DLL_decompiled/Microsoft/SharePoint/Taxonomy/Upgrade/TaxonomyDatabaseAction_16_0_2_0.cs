using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("16.0.2.0")]
internal class TaxonomyDatabaseAction_16_0_2_0 : TaxonomyDatabaseAction
{
	public override string Description => "This upgrade adds a new index to ECMTermLabel to improve performance.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(6846677u, "Updating database with new SQL indexes.");
		((SPDatabaseAction)this).ExecuteSql("\r\n-- IX_ECMTermSet_TermId [sic]\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[ECMTermLabel]') AND name = 'IX_ECMTermSet_TermId')\r\nBEGIN\r\n\r\n    CREATE NONCLUSTERED INDEX [IX_ECMTermSet_TermId] ON [dbo].[ECMTermLabel] ([TermId]) \r\n\r\nEND\r\nGO\r\n\r\nIF (EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE fill_factor <> 95 AND name='IX_ECMTermSet_TermId' AND object_id=object_id(N'[dbo].[ECMTermLabel]'))\r\nOR EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE no_recompute = 0 AND name='IX_ECMTermSet_TermId' AND object_id=object_id(N'[dbo].[ECMTermLabel]')))\r\nBEGIN\r\nALTER INDEX [IX_ECMTermSet_TermId] ON [dbo].[ECMTermLabel] REBUILD WITH (ONLINE=OFF,STATISTICS_NORECOMPUTE=ON\r\n    ,FILLFACTOR=95 --DELETE_SQL_AZURE\r\n    )\r\nEND\r\nGO\r\n");
		((SPAction)this).Log.InfoTag(6846678u, "Updated database with new SQL indexes.");
	}
}
