using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("15.0.5.0")]
internal class TaxonomyDatabaseAction_15_0_5_0 : TaxonomyDatabaseAction
{
	public override string Description => "This upgrade updates the ECMTermSetMembership table for Pinning.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(6842320u, "Updating ECMTermSetMembership table for Pinning.");
		((SPDatabaseAction)this).ExecuteSql("\r\nIF NOT EXISTS (SELECT TOP 1 column_id FROM sys.columns WHERE object_id = object_id(N'[dbo].[ECMTermSetMembership]') AND name= N'PinSourceTermSetId')\r\nBEGIN\r\nALTER TABLE [dbo].[ECMTermSetMembership]\r\nADD PinSourceTermSetId int NOT NULL DEFAULT 0\r\nEND\r\nGO\r\n");
		((SPAction)this).Log.InfoTag(6842321u, "Updated ECMTermSetMembership table for Pinning.");
	}
}
