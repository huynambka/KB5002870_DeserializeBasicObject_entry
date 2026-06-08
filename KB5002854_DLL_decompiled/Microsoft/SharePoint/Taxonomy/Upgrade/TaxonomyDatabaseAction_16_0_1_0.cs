using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal class TaxonomyDatabaseAction_16_0_1_0 : TaxonomyDatabaseAction
{
	public override string Description => "This upgrade adds new indexes to ECMTerm, ECMTermSet, and ECMTermDescription to improve performance.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(6846675u, "Updating database with new SQL indexes.");
		((SPDatabaseAction)this).ExecuteSql("\r\n-- IX_ECMTerm_Id\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[ECMTerm]') AND name = 'IX_ECMTerm_Id')\r\nBEGIN\r\n\r\n    CREATE NONCLUSTERED INDEX [IX_ECMTerm_Id] ON [dbo].[ECMTerm] ([Id]) \r\n\r\nEND\r\nGO\r\n\r\nIF (EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE fill_factor <> 100 AND name='IX_ECMTerm_Id' AND object_id=object_id(N'[dbo].[ECMTerm]'))\r\nOR EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE no_recompute = 0 AND name='IX_ECMTerm_Id' AND object_id=object_id(N'[dbo].[ECMTerm]')))\r\nBEGIN\r\nALTER INDEX [IX_ECMTerm_Id] ON [dbo].[ECMTerm] REBUILD WITH (ONLINE=OFF,STATISTICS_NORECOMPUTE=ON\r\n    ,FILLFACTOR=100 --DELETE_SQL_AZURE\r\n    )\r\nEND\r\nGO\r\n\r\n-- IX_ECMTermSet_UniqueId\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[ECMTermSet]') AND name = 'IX_ECMTermSet_UniqueId')\r\nBEGIN\r\n\r\n    CREATE NONCLUSTERED INDEX [IX_ECMTermSet_UniqueId] ON [dbo].[ECMTermSet] ([UniqueId]) \r\n\r\nEND\r\nGO\r\n\r\nIF (EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE fill_factor <> 95 AND name='IX_ECMTermSet_UniqueId' AND object_id=object_id(N'[dbo].[ECMTermSet]'))\r\nOR EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE no_recompute = 0 AND name='IX_ECMTermSet_UniqueId' AND object_id=object_id(N'[dbo].[ECMTermSet]')))\r\nBEGIN\r\nALTER INDEX [IX_ECMTermSet_UniqueId] ON [dbo].[ECMTermSet] REBUILD WITH (ONLINE=OFF,STATISTICS_NORECOMPUTE=ON\r\n    ,FILLFACTOR=95 --DELETE_SQL_AZURE\r\n    )\r\nEND\r\nGO\r\n\r\n-- IX_ECMTermDescription_TermId\r\n\r\nIF NOT EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE object_id = object_id(N'[dbo].[ECMTermDescription]') AND name = 'IX_ECMTermDescription_TermId')\r\nBEGIN\r\n\r\n    CREATE NONCLUSTERED INDEX [IX_ECMTermDescription_TermId] ON [dbo].[ECMTermDescription] ([TermId]) \r\n\r\nEND\r\nGO\r\n\r\nIF (EXISTS (SELECT TOP 1 1 FROM sys.indexes WHERE fill_factor <> 95 AND name='IX_ECMTermDescription_TermId' AND object_id=object_id(N'[dbo].[ECMTermDescription]'))\r\nOR EXISTS (SELECT TOP 1 1 FROM sys.stats WHERE no_recompute = 0 AND name='IX_ECMTermDescription_TermId' AND object_id=object_id(N'[dbo].[ECMTermDescription]')))\r\nBEGIN\r\nALTER INDEX [IX_ECMTermDescription_TermId] ON [dbo].[ECMTermDescription] REBUILD WITH (ONLINE=OFF,STATISTICS_NORECOMPUTE=ON\r\n    ,FILLFACTOR=95 --DELETE_SQL_AZURE\r\n    )\r\nEND\r\nGO\r\n");
		((SPAction)this).Log.InfoTag(6846676u, "Updated database with new SQL indexes.");
	}
}
