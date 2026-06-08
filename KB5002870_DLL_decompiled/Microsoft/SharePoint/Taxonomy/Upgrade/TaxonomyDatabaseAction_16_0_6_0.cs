using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("16.0.6.0")]
internal class TaxonomyDatabaseAction_16_0_6_0 : TaxonomyDatabaseAction
{
	public override string Description => "This upgrade adds a column ECMServiceSettings.IsReadOnly for the read-only tenant feature.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(6943970u, "Updating the ECMServiceSettings table with a new column.");
		((SPDatabaseAction)this).ExecuteSql("\r\nIF NOT EXISTS (SELECT 1 FROM sys.all_columns AS SAC\r\nWHERE \r\n    SAC.object_id = OBJECT_ID(N'[dbo].[ECMServiceSettings]') AND\r\n    SAC.name = 'IsReadOnly')\r\nBEGIN\r\n    ALTER TABLE [dbo].[ECMServiceSettings] ADD\r\n[IsReadOnly] bit NULL DEFAULT 0\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_ECMServiceSettings_PartitionId]') AND type = 'IF')\r\n    EXEC sys.sp_refreshsqlmodule '[dbo].[TVF_ECMServiceSettings_PartitionId]'\r\n\r\n\r\nDECLARE @ViewName sysname\r\nDECLARE viewsToRefresh CURSOR LOCAL FAST_FORWARD FOR\r\n    SELECT N'[' +\r\n        OBJECT_SCHEMA_NAME(sed.referencing_id) +\r\n        N'].[' +\r\n        OBJECT_NAME(sed.referencing_id) +\r\n        N']'\r\n    FROM sys.sql_expression_dependencies AS sed\r\n    INNER JOIN sys.objects AS o\r\n    ON o.object_id = sed.referencing_id\r\n        AND o.type = 'V'\r\n    WHERE sed.referenced_id = OBJECT_ID('[dbo].[ECMServiceSettings]')\r\n\r\nOPEN viewsToRefresh\r\nWHILE 1 = 1\r\nBEGIN\r\n    FETCH NEXT FROM viewsToRefresh INTO @ViewName\r\n    IF @@FETCH_STATUS <> 0 \r\n        BREAK\r\n    EXEC sys.sp_refreshview @ViewName\r\nEND\r\nCLOSE viewsToRefresh\r\nDEALLOCATE viewsToRefresh\r\n\r\nEND\r\nGO\r\n");
		((SPAction)this).Log.InfoTag(6943971u, "Updated the ECMServiceSettings table with a new column.");
	}
}
