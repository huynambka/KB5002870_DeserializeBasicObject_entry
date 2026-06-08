using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("16.0.3.0")]
internal class TaxonomyDatabaseAction_16_0_3_0 : TaxonomyDatabaseAction
{
	public override string Description => "This upgrade adds a new index to ECMTermProperty to improve performance.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(6846679u, "Updating database with new SQL indexes.");
		((SPDatabaseAction)this).ExecuteSql("\r\n-- IX_ECMTermProperty_TermId\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[ECMTermProperty]') AND name = 'IX_ECMTermProperty_TermId')\r\nBEGIN\r\n\r\n    CREATE NONCLUSTERED INDEX [IX_ECMTermProperty_TermId] ON [dbo].[ECMTermProperty] ([TermId]) \r\n\r\nEND\r\nGO\r\n\r\nIF (EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE fill_factor <> 100 AND name='IX_ECMTermProperty_TermId' AND object_id=object_id(N'[dbo].[ECMTermProperty]'))\r\nOR EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE no_recompute = 0 AND name='IX_ECMTermProperty_TermId' AND object_id=object_id(N'[dbo].[ECMTermProperty]')))\r\nBEGIN\r\nALTER INDEX [IX_ECMTermProperty_TermId] ON [dbo].[ECMTermProperty] REBUILD WITH (ONLINE=OFF,STATISTICS_NORECOMPUTE=ON\r\n    ,FILLFACTOR=100 --DELETE_SQL_AZURE\r\n    )\r\nEND\r\nGO\r\n");
		((SPAction)this).Log.InfoTag(6846680u, "Updated database with new SQL indexes.");
	}
}
