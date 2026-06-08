namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.28.0")]
internal class EnsureAppInstallationPropertiesCatalog : SPSiteWssAction
{
	public override string Description => "Adds the App Installation Properties Catalog to the Root Web.";

	public override void Upgrade()
	{
		SPSite site = base.Site;
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb == null)
		{
			base.Log.InfoTag(2458571u, "No root web existed.");
		}
		site.Request.AddOnProvision(rootWeb.Url, 0, 7, bProvisionOnlyUnique: false);
	}
}
