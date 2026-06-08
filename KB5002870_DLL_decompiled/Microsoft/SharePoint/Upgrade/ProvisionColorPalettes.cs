namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.24.0")]
internal class ProvisionColorPalettes : SPSiteWssAction
{
	public override string Description => "Provision OOB color palettes.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2455315u, "Provisioning Palette001.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette001.spcolor", "Lists\\Themes", "15", "Palette001.spcolor");
		base.Log.InfoTag(2455316u, "Provisioning Palette002.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette002.spcolor", "Lists\\Themes", "15", "Palette002.spcolor");
		base.Log.InfoTag(2455317u, "Provisioning Palette003.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette003.spcolor", "Lists\\Themes", "15", "Palette003.spcolor");
		base.Log.InfoTag(2455318u, "Provisioning Palette004.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette004.spcolor", "Lists\\Themes", "15", "Palette004.spcolor");
		base.Log.InfoTag(2455319u, "Provisioning Palette005.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette005.spcolor", "Lists\\Themes", "15", "Palette005.spcolor");
		base.Log.InfoTag(2455320u, "Provisioning Palette006.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette006.spcolor", "Lists\\Themes", "15", "Palette006.spcolor");
		base.Log.InfoTag(2455321u, "Provisioning Palette007.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette007.spcolor", "Lists\\Themes", "15", "Palette007.spcolor");
		base.Log.InfoTag(2455322u, "Provisioning Palette008.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette008.spcolor", "Lists\\Themes", "15", "Palette008.spcolor");
		base.Log.InfoTag(2455323u, "Provisioning Palette009.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette009.spcolor", "Lists\\Themes", "15", "Palette009.spcolor");
		base.Log.InfoTag(2455324u, "Provisioning Palette010.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette010.spcolor", "Lists\\Themes", "15", "Palette010.spcolor");
		base.Log.InfoTag(2455325u, "Provisioning Palette011.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette011.spcolor", "Lists\\Themes", "15", "Palette011.spcolor");
		base.Log.InfoTag(2455326u, "Provisioning Palette012.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette012.spcolor", "Lists\\Themes", "15", "Palette012.spcolor");
		base.Log.InfoTag(2455327u, "Provisioning Palette013.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette013.spcolor", "Lists\\Themes", "15", "Palette013.spcolor");
		base.Log.InfoTag(2455328u, "Provisioning Palette014.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette014.spcolor", "Lists\\Themes", "15", "Palette014.spcolor");
		base.Log.InfoTag(2455329u, "Provisioning Palette015.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette015.spcolor", "Lists\\Themes", "15", "Palette015.spcolor");
		base.Log.InfoTag(2455330u, "Provisioning Palette016.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette016.spcolor", "Lists\\Themes", "15", "Palette016.spcolor");
		base.Log.InfoTag(2455331u, "Provisioning Palette017.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette017.spcolor", "Lists\\Themes", "15", "Palette017.spcolor");
		base.Log.InfoTag(2455360u, "Provisioning Palette018.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette018.spcolor", "Lists\\Themes", "15", "Palette018.spcolor");
		base.Log.InfoTag(2458525u, "Provisioning Palette019.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette019.spcolor", "Lists\\Themes", "15", "Palette019.spcolor");
		base.Log.InfoTag(2458526u, "Provisioning Palette020.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette020.spcolor", "Lists\\Themes", "15", "Palette020.spcolor");
		base.Log.InfoTag(2458527u, "Provisioning Palette021.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette021.spcolor", "Lists\\Themes", "15", "Palette021.spcolor");
		base.Log.InfoTag(2458528u, "Provisioning Palette022.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette022.spcolor", "Lists\\Themes", "15", "Palette022.spcolor");
		base.Log.InfoTag(2458529u, "Provisioning Palette023.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette023.spcolor", "Lists\\Themes", "15", "Palette023.spcolor");
		base.Log.InfoTag(2458530u, "Provisioning Palette024.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette024.spcolor", "Lists\\Themes", "15", "Palette024.spcolor");
		base.Log.InfoTag(2458531u, "Provisioning Palette025.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette025.spcolor", "Lists\\Themes", "15", "Palette025.spcolor");
		base.Log.InfoTag(2458560u, "Provisioning Palette026.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette026.spcolor", "Lists\\Themes", "15", "Palette026.spcolor");
		base.Log.InfoTag(2458561u, "Provisioning Palette027.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette027.spcolor", "Lists\\Themes", "15", "Palette027.spcolor");
		base.Log.InfoTag(2458562u, "Provisioning Palette028.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette028.spcolor", "Lists\\Themes", "15", "Palette028.spcolor");
		base.Log.InfoTag(2458563u, "Provisioning Palette029.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette029.spcolor", "Lists\\Themes", "15", "Palette029.spcolor");
		base.Log.InfoTag(2458564u, "Provisioning Palette030.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette030.spcolor", "Lists\\Themes", "15", "Palette030.spcolor");
		base.Log.InfoTag(2458565u, "Provisioning Palette031.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "Palette031.spcolor", "Lists\\Themes", "15", "Palette031.spcolor");
	}
}
