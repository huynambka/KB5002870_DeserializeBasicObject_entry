using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("16.0.9.0")]
internal class TaxonomyDatabaseAction_16_0_9_0 : TaxonomyDatabaseAction
{
	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(TaggingUtilities.ReserveTag(23856029u), "Recalculating the ECMUsage Table");
		string text = TaxonomyDatabaseAction.ConvertScriptToServiceDBNamespace("\r\nSET NOCOUNT ON\r\n\r\nDELETE FROM [tax].ECMUsage\r\nWHERE PartitionId <> '00000000-0000-0000-0000-000000000000'\r\n\r\nIF EXISTS (SELECT TOP 1 1 FROM\r\n[tax].ECMUsage\r\nWHERE PartitionId = '00000000-0000-0000-0000-000000000000')\r\nBEGIN\r\n\r\nINSERT INTO [tax].ECMUsage\r\n(PartitionId, ObjectType, ObjectCount)\r\nSELECT\r\n    PartitionId,\r\n    1,\r\n    ObjectCount\r\nFROM (SELECT PartitionId, COUNT(*) AS ObjectCount\r\n    FROM [tax].ECMTerm\r\n    GROUP BY PartitionId) temp\r\n\r\nINSERT INTO [tax].ECMUsage\r\n(PartitionId, ObjectType, ObjectCount)\r\nSELECT\r\n    PartitionId,\r\n    2,\r\n    ObjectCount\r\nFROM (SELECT ts.PartitionId, COUNT(*) AS ObjectCount\r\n    FROM [tax].ECMTermSet AS ts\r\n    CROSS APPLY [tax].TVF_ECMGroup_PartitionIdId(ts.PartitionId, ts.GroupId) AS g\r\n    WHERE g.Type <> 2 \r\n    GROUP BY ts.PartitionId) temp\r\n\r\nINSERT INTO [tax].ECMUsage\r\n(PartitionId, ObjectType, ObjectCount)\r\nSELECT\r\n    PartitionId,\r\n    3,\r\n    ObjectCount\r\nFROM (SELECT PartitionId, COUNT(*) AS ObjectCount\r\n    FROM [tax].ECMGroup\r\n    WHERE Type <> 2 \r\n    GROUP BY PartitionId) temp\r\n\r\nINSERT INTO [tax].ECMUsage\r\n(PartitionId, ObjectType, ObjectCount)\r\nSELECT\r\n    PartitionId,\r\n    6,\r\n    ObjectCount\r\nFROM (SELECT PartitionId, COUNT(*) AS ObjectCount\r\n    FROM [tax].ECMTermLabel\r\n    GROUP BY PartitionId) temp\r\n\r\nINSERT INTO [tax].ECMUsage\r\n(PartitionId, ObjectType, ObjectCount)\r\nSELECT\r\n    PartitionId,\r\n    7,\r\n    ObjectCount\r\nFROM (SELECT PartitionId, COUNT(*) AS ObjectCount\r\n    FROM [tax].ECMTermProperty\r\n    GROUP BY PartitionId) temp\r\nEND\r\nGO");
		((SPDatabaseAction)this).ExecuteSql(text);
		((SPAction)this).Log.InfoTag(TaggingUtilities.ReserveTag(23856030u), "Recalculating the ECMUsage Table");
	}
}
