using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200323F RID: 12863
	[TargetSchemaVersion("15.0.22.0")]
	internal class RemoveOOBSPThmxFiles : SPSiteWssAction
	{
		// Token: 0x17009DCA RID: 40394
		// (get) Token: 0x0601E8D7 RID: 125143 RVA: 0x00A853A8 File Offset: 0x00A835A8
		public override string Description
		{
			get
			{
				return "Remove OOB SPThmx files from theme gallery.";
			}
		}

		// Token: 0x0601E8D8 RID: 125144 RVA: 0x00A853B0 File Offset: 0x00A835B0
		public override void Upgrade()
		{
			base.Log.InfoTag(2458519U, "Deleting Ephemeral.spthmx.");
			SPUtility.RemoveFileFromThemeGallery(base.Site, "ephemeral.spthmx", "15");
			base.Log.InfoTag(2458520U, "Deleting Fresh.spthmx.");
			SPUtility.RemoveFileFromThemeGallery(base.Site, "fresh.spthmx", "15");
			base.Log.InfoTag(2458521U, "Deleting Monochromatic.spthmx.");
			SPUtility.RemoveFileFromThemeGallery(base.Site, "monochromatic.spthmx", "15");
			base.Log.InfoTag(2458522U, "Deleting Organic.spthmx.");
			SPUtility.RemoveFileFromThemeGallery(base.Site, "organic.spthmx", "15");
			base.Log.InfoTag(2458523U, "Deleting SharePointPersonality.spthmx.");
			SPUtility.RemoveFileFromThemeGallery(base.Site, "sharepointpersonality.spthmx", "15");
			base.Log.InfoTag(2458524U, "Deleting WildCard.spthmx.");
			SPUtility.RemoveFileFromThemeGallery(base.Site, "wildcard.spthmx", "15");
		}
	}
}
