namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.30.0")]
internal class AddPalette32 : SPSiteWssAction
{
	public override string Description => "Upgrade action that provisions palette032.spcolor.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458572u, "Attempting to provision palette032.spcolor");
		SPUtility.ProvisionFileInThemeGallery(base.Site, "palette032.spcolor", "Lists\\Themes", "15", "palette032");
	}
}
