using System;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.33.0")]
internal class RemoveOldSPFontFiles : SPSiteWssAction
{
	public override string Description => "Remove old SPFont files.";

	public override void Upgrade()
	{
		try
		{
			SPUtility.RemoveFileFromThemeGallery(base.Site, "gillsans.spfont", "15");
		}
		catch (Exception exception)
		{
			base.Log.WarningTag(2483909u, "Error while removing old OOB SPFont files.", exception);
		}
	}
}
