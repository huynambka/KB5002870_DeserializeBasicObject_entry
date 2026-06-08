using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("14.0.8.0")]
internal class TaxonomyDatabaseAction_14_0_8_0 : TaxonomyDatabaseAction
{
	public override string Description => "This upgrade updates the partition index of ECMChangeLog table.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(6842310u, "Updating the ECMChangeLog partition index.");
		((SPDatabaseAction)this).ExecuteSql("\r\n        IF EXISTS ( SELECT \r\n                         TOP 1 ic.index_column_id\r\n                    FROM\r\n                        sys.index_columns ic\r\n                    INNER JOIN\r\n                        sys.Columns c\r\n                    ON \r\n                        ic.object_id = c.object_id\r\n                    AND\r\n                        ic.object_id = OBJECT_ID(N'dbo.ECMChangeLog')\r\n                    AND\r\n                        ic.column_id = c.column_id\r\n                    AND\r\n                        ic.index_id <> 1\r\n                    AND\r\n                        ic.index_column_id = 1\r\n                    AND\r\n                        c.name = N'ChangeTime')\r\n        BEGIN\r\n            DROP INDEX dbo.ECMChangeLog.IX_ECMChangeLog_Partition\r\n            \r\n            CREATE INDEX IX_ECMChangeLog_Partition\r\n                ON [dbo].[ECMChangeLog]\r\n                (\r\n                PartitionId\r\n                ,ChangeTime \r\n                )\r\n        END\r\n        GO\r\n");
		((SPAction)this).Log.InfoTag(6842311u, "Updated the ECMChangeLog partition index.");
	}
}
