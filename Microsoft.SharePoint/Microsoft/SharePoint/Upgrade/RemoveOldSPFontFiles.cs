using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003249 RID: 12873
	[TargetSchemaVersion("15.0.33.0")]
	internal class RemoveOldSPFontFiles : SPSiteWssAction
	{
		// Token: 0x17009DD4 RID: 40404
		// (get) Token: 0x0601E8F6 RID: 125174 RVA: 0x00A861F2 File Offset: 0x00A843F2
		public override string Description
		{
			get
			{
				return "Remove old SPFont files.";
			}
		}

		// Token: 0x0601E8F7 RID: 125175 RVA: 0x00A861FC File Offset: 0x00A843FC
		public override void Upgrade()
		{
			try
			{
				SPUtility.RemoveFileFromThemeGallery(base.Site, "gillsans.spfont", "15");
			}
			catch (Exception ex)
			{
				base.Log.WarningTag(2483909U, "Error while removing old OOB SPFont files.", ex);
			}
		}
	}
}
