using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003240 RID: 12864
	[TargetSchemaVersion("15.0.24.0")]
	internal class ProvisionColorPalettes : SPSiteWssAction
	{
		// Token: 0x17009DCB RID: 40395
		// (get) Token: 0x0601E8DA RID: 125146 RVA: 0x00A854C1 File Offset: 0x00A836C1
		public override string Description
		{
			get
			{
				return "Provision OOB color palettes.";
			}
		}

		// Token: 0x0601E8DB RID: 125147 RVA: 0x00A854C8 File Offset: 0x00A836C8
		public override void Upgrade()
		{
			base.Log.InfoTag(2455315U, "Provisioning Palette001.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette001.spcolor", "Lists\\Themes", "15", "Palette001.spcolor");
			base.Log.InfoTag(2455316U, "Provisioning Palette002.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette002.spcolor", "Lists\\Themes", "15", "Palette002.spcolor");
			base.Log.InfoTag(2455317U, "Provisioning Palette003.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette003.spcolor", "Lists\\Themes", "15", "Palette003.spcolor");
			base.Log.InfoTag(2455318U, "Provisioning Palette004.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette004.spcolor", "Lists\\Themes", "15", "Palette004.spcolor");
			base.Log.InfoTag(2455319U, "Provisioning Palette005.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette005.spcolor", "Lists\\Themes", "15", "Palette005.spcolor");
			base.Log.InfoTag(2455320U, "Provisioning Palette006.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette006.spcolor", "Lists\\Themes", "15", "Palette006.spcolor");
			base.Log.InfoTag(2455321U, "Provisioning Palette007.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette007.spcolor", "Lists\\Themes", "15", "Palette007.spcolor");
			base.Log.InfoTag(2455322U, "Provisioning Palette008.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette008.spcolor", "Lists\\Themes", "15", "Palette008.spcolor");
			base.Log.InfoTag(2455323U, "Provisioning Palette009.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette009.spcolor", "Lists\\Themes", "15", "Palette009.spcolor");
			base.Log.InfoTag(2455324U, "Provisioning Palette010.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette010.spcolor", "Lists\\Themes", "15", "Palette010.spcolor");
			base.Log.InfoTag(2455325U, "Provisioning Palette011.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette011.spcolor", "Lists\\Themes", "15", "Palette011.spcolor");
			base.Log.InfoTag(2455326U, "Provisioning Palette012.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette012.spcolor", "Lists\\Themes", "15", "Palette012.spcolor");
			base.Log.InfoTag(2455327U, "Provisioning Palette013.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette013.spcolor", "Lists\\Themes", "15", "Palette013.spcolor");
			base.Log.InfoTag(2455328U, "Provisioning Palette014.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette014.spcolor", "Lists\\Themes", "15", "Palette014.spcolor");
			base.Log.InfoTag(2455329U, "Provisioning Palette015.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette015.spcolor", "Lists\\Themes", "15", "Palette015.spcolor");
			base.Log.InfoTag(2455330U, "Provisioning Palette016.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette016.spcolor", "Lists\\Themes", "15", "Palette016.spcolor");
			base.Log.InfoTag(2455331U, "Provisioning Palette017.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette017.spcolor", "Lists\\Themes", "15", "Palette017.spcolor");
			base.Log.InfoTag(2455360U, "Provisioning Palette018.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette018.spcolor", "Lists\\Themes", "15", "Palette018.spcolor");
			base.Log.InfoTag(2458525U, "Provisioning Palette019.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette019.spcolor", "Lists\\Themes", "15", "Palette019.spcolor");
			base.Log.InfoTag(2458526U, "Provisioning Palette020.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette020.spcolor", "Lists\\Themes", "15", "Palette020.spcolor");
			base.Log.InfoTag(2458527U, "Provisioning Palette021.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette021.spcolor", "Lists\\Themes", "15", "Palette021.spcolor");
			base.Log.InfoTag(2458528U, "Provisioning Palette022.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette022.spcolor", "Lists\\Themes", "15", "Palette022.spcolor");
			base.Log.InfoTag(2458529U, "Provisioning Palette023.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette023.spcolor", "Lists\\Themes", "15", "Palette023.spcolor");
			base.Log.InfoTag(2458530U, "Provisioning Palette024.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette024.spcolor", "Lists\\Themes", "15", "Palette024.spcolor");
			base.Log.InfoTag(2458531U, "Provisioning Palette025.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette025.spcolor", "Lists\\Themes", "15", "Palette025.spcolor");
			base.Log.InfoTag(2458560U, "Provisioning Palette026.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette026.spcolor", "Lists\\Themes", "15", "Palette026.spcolor");
			base.Log.InfoTag(2458561U, "Provisioning Palette027.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette027.spcolor", "Lists\\Themes", "15", "Palette027.spcolor");
			base.Log.InfoTag(2458562U, "Provisioning Palette028.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette028.spcolor", "Lists\\Themes", "15", "Palette028.spcolor");
			base.Log.InfoTag(2458563U, "Provisioning Palette029.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette029.spcolor", "Lists\\Themes", "15", "Palette029.spcolor");
			base.Log.InfoTag(2458564U, "Provisioning Palette030.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette030.spcolor", "Lists\\Themes", "15", "Palette030.spcolor");
			base.Log.InfoTag(2458565U, "Provisioning Palette031.spcolor");
			SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette031.spcolor", "Lists\\Themes", "15", "Palette031.spcolor");
		}
	}
}
