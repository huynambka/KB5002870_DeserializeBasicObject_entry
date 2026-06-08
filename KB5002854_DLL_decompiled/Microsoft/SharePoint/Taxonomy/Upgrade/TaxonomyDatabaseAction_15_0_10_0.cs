using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("15.0.10.0")]
internal class TaxonomyDatabaseAction_15_0_10_0 : TaxonomyDatabaseAction
{
	public override string Description => "This upgrade updates the ECMTerm and ECMTermSetMembership tables.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(6842327u, "Updating ECMTerm and ECMTermSetMembership tables.");
		((SPDatabaseAction)this).ExecuteSql("\r\nIF EXISTS (SELECT * FROM sysindexes WHERE id = object_id('[dbo].[ECMTerm]') AND name = 'IX_ECMTerm_PartitionIdUniqueIdId') DROP INDEX [dbo].[ECMTerm].[IX_ECMTerm_PartitionIdUniqueIdId]\r\nGO\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE object_id = object_id(N'[dbo].[TVF_ECMTerm_PartitionIdUniqueIdId]') AND type = 'IF')\r\n    DROP FUNCTION [dbo].[TVF_ECMTerm_PartitionIdUniqueIdId]\r\nGO\r\n\r\nALTER TABLE [dbo].[ECMTermSetMembership] ALTER COLUMN PinSourceTermSetId int null\r\n\r\nDECLARE @name nvarchar(1000), @sql nvarchar(2000)\r\n\r\nSELECT @name = sd.Name FROM sys.columns sc INNER JOIN sys.default_constraints sd\r\nON sc.object_id = sd.parent_object_id\r\nAND sc.object_id = object_id('[dbo].[ECMTermSetMembership]')\r\nAND sd.type = 'D' and sd.parent_column_id = sc.column_id\r\nAND sc.name = 'PinSourceTermSetId'\r\n\r\nIF @name IS NOT NULL\r\nBEGIN\r\nSET @sql = N'ALTER TABLE [dbo].[ECMTermSetMembership] DROP CONSTRAINT ' + @name\r\nexecute sp_executesql @sql\r\nEND\r\n\r\nGO\r\n\r\nUPDATE ECMTermSetMembership\r\nSET PinSourceTermSetId = NULL\r\nWHERE PinSourceTermSetId = 0\r\n\r\nGO\r\n");
		((SPAction)this).Log.InfoTag(6842328u, "Updated ECMTerm and ECMTermSetMembership tables.");
	}
}
