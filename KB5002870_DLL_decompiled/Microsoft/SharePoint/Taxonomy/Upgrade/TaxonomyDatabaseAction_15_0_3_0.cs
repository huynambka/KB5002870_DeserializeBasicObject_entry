using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("15.0.3.0")]
internal class TaxonomyDatabaseAction_15_0_3_0 : TaxonomyDatabaseAction
{
	public override string Description => "This upgrade updates the ECMTermProperty table for Terms.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(6842316u, "Updating ECMTermProperty table for Terms.");
		((SPDatabaseAction)this).ExecuteSql("\r\nIF  EXISTS (SELECT * FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'[dbo].[ECMTermProperty]') AND name = N'FK_ECMTermProperty_TermId')\r\nALTER TABLE [dbo].[ECMTermProperty] DROP CONSTRAINT [FK_ECMTermProperty_TermId]\r\nGO\r\n");
		((SPAction)this).Log.InfoTag(6842317u, "Updated ECMTermProperty table for Terms.");
	}
}
