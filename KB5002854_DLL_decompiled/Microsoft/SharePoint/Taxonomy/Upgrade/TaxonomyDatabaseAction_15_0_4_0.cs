using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[TargetSchemaVersion("15.0.4.0")]
internal class TaxonomyDatabaseAction_15_0_4_0 : TaxonomyDatabaseAction
{
	public override string Description => "This upgrade updates the ECMTermProperty table for Terms to have larger PropertyValues.";

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(6842318u, "Updating ECMTermProperty table for PropertyValueSize.");
		((SPDatabaseAction)this).ExecuteSql("\r\nDECLARE @maxLength int\r\nSELECT \r\n    @maxLength = max_length\r\nFROM \r\n    sys.columns \r\nWHERE \r\n    object_id = OBJECT_ID(N'dbo.ECMTermProperty')\r\nAND\r\n    name = 'PropertyValue'\r\n\r\nIF @maxLength <> -1\r\nBEGIN\r\n\tALTER TABLE [dbo].[ECMTermProperty]\r\n\tALTER COLUMN PropertyValue nvarchar(max)\r\nEND\r\n\r\nGO\r\n");
		((SPAction)this).Log.InfoTag(6842319u, "Updated ECMTermProperty table for PropertyValueSize.");
	}
}
