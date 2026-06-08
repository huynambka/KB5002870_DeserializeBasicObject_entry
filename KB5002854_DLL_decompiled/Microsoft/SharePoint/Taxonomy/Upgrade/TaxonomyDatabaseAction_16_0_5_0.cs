using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("16.0.5.0")]
internal class TaxonomyDatabaseAction_16_0_5_0 : TaxonomyDatabaseAction
{
	public override string Description => "This upgrade adds a new index to ECMUsedTerms to improve performance.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(6846683u, "Updating database with new SQL indexes.");
		((SPDatabaseAction)this).ExecuteSql("\r\n-- IX_ECMUsedTerms_TermId\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[ECMUsedTerms]') AND name = 'IX_ECMUsedTerms_TermId')\r\nBEGIN\r\n\r\n    CREATE NONCLUSTERED INDEX [IX_ECMUsedTerms_TermId] ON [dbo].[ECMUsedTerms] ([TermId]) \r\n\r\nEND\r\nGO\r\n\r\n\r\nIF (EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE fill_factor <> 95 AND name='IX_ECMUsedTerms_TermId' AND object_id=object_id(N'[dbo].[ECMUsedTerms]'))\r\nOR EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE no_recompute = 0 AND name='IX_ECMUsedTerms_TermId' AND object_id=object_id(N'[dbo].[ECMUsedTerms]')))\r\nBEGIN\r\nALTER INDEX [IX_ECMUsedTerms_TermId] ON [dbo].[ECMUsedTerms] REBUILD WITH (ONLINE=OFF,STATISTICS_NORECOMPUTE=ON\r\n    ,FILLFACTOR=95 --DELETE_SQL_AZURE\r\n    )\r\nEND\r\nGO\r\n");
		((SPAction)this).Log.InfoTag(6846684u, "Updated database with new SQL indexes.");
	}
}
