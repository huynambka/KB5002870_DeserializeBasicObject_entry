using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("16.0.10.0")]
internal class TaxonomyDatabaseExtensionAction_16_0_10_0 : TaxonomyDatabaseExtensionAction
{
	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(TaggingUtilities.ReserveTag(8991373u), "Drop triggers for updating ECMUsage");
		((SPDatabaseAction)this).ExecuteSql("\r\nIF EXISTS (SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[tax].trigger_ECM_OnGroupDelete')) DROP TRIGGER [tax].trigger_ECM_OnGroupDelete\r\nGO\r\n\r\nIF EXISTS (SELECT * FROM sys.triggers WHERE object_id = OBJECT_ID(N'[tax].trigger_ECM_OnTermSetDelete')) DROP TRIGGER [tax].trigger_ECM_OnTermSetDelete\r\nGO\r\n\r\nCREATE TRIGGER [tax].trigger_ECM_OnTermSetDelete ON [tax].ECMTermSet\r\nAFTER DELETE\r\nAS \r\n    IF (EXISTS (SELECT TOP 1 1\r\n      FROM \r\n        deleted d\r\n      INNER JOIN\r\n        ECMTermProperty tp\r\n      ON\r\n        d.PartitionId = tp.PartitionId\r\n      AND\r\n        d.Id = tp.TermSetId))\r\n    BEGIN\r\n        DELETE FROM ECMTermProperty \r\n        FROM \r\n            deleted d\r\n        INNER JOIN\r\n            ECMTermProperty tp\r\n        ON\r\n            d.PartitionId = tp.PartitionId\r\n        AND\r\n            d.Id = tp.TermSetId\r\n    END\r\nGO\r\n");
		((SPAction)this).Log.InfoTag(TaggingUtilities.ReserveTag(8991374u), "Drop triggers for updating ECMUsage");
	}
}
