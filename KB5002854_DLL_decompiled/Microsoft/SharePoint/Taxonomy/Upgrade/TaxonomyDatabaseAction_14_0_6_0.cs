using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("14.0.6.0")]
internal class TaxonomyDatabaseAction_14_0_6_0 : TaxonomyDatabaseAction
{
	public override string Description => "This upgrade updates the name column of ECMTermSet table.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(6842306u, "Updating the ECMTermSet name column.");
		((SPDatabaseAction)this).ExecuteSql("\r\n        IF EXISTS (\tSELECT \r\n                        TOP 1 index_id \r\n                    FROM \r\n                        sys.Indexes\r\n                    WHERE \r\n                        object_id = OBJECT_ID(N'dbo.ECMTermSet')\r\n                    AND\r\n                        name = 'IX_ECMTermSet_Name')\r\n        BEGIN\r\n            DROP INDEX dbo.ECMTermSet.IX_ECMTermSet_Name\r\n        END\r\n        GO\r\n\r\n        DECLARE @maxLength int\r\n        SELECT \r\n            @maxLength = max_length\r\n        FROM \r\n            sys.columns \r\n        WHERE \r\n            object_id = OBJECT_ID(N'dbo.ECMTermSet')\r\n        AND\r\n            name = 'Name'\r\n        \r\n        IF @maxLength <> -1\r\n        BEGIN\r\n            ALTER TABLE dbo.ECMTermSet ALTER COLUMN Name nvarchar(max)\r\n\r\n            UPDATE ets\r\n            SET \r\n                ets.Name = convert(nvarchar(10), el.WorkingLanguageId) + N'|' + ets.name\r\n            FROM\r\n                ECMTermSet ets\r\n            INNER JOIN\r\n                ECMLanguage el\r\n            ON\r\n                el.PartitionId = ets.PartitionId\r\n            AND\r\n                el.IsDefaultLanguage = 1\r\n        \r\n        END\r\n        GO\r\n        \r\n        ");
		((SPAction)this).Log.InfoTag(6842307u, "Updated the ECMTermSet name column.");
	}
}
