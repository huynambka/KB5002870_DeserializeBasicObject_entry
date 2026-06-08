namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.22.0")]
internal class RemoveOOBSPThmxFiles : SPSiteWssAction
{
	public override string Description => "Remove OOB SPThmx files from theme gallery.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458519u, "Deleting Ephemeral.spthmx.");
		SPUtility.RemoveFileFromThemeGallery(base.Site, "ephemeral.spthmx", "15");
		base.Log.InfoTag(2458520u, "Deleting Fresh.spthmx.");
		SPUtility.RemoveFileFromThemeGallery(base.Site, "fresh.spthmx", "15");
		base.Log.InfoTag(2458521u, "Deleting Monochromatic.spthmx.");
		SPUtility.RemoveFileFromThemeGallery(base.Site, "monochromatic.spthmx", "15");
		base.Log.InfoTag(2458522u, "Deleting Organic.spthmx.");
		SPUtility.RemoveFileFromThemeGallery(base.Site, "organic.spthmx", "15");
		base.Log.InfoTag(2458523u, "Deleting SharePointPersonality.spthmx.");
		SPUtility.RemoveFileFromThemeGallery(base.Site, "sharepointpersonality.spthmx", "15");
		base.Log.InfoTag(2458524u, "Deleting WildCard.spthmx.");
		SPUtility.RemoveFileFromThemeGallery(base.Site, "wildcard.spthmx", "15");
	}
}
