namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.36.0")]
internal class EnsureAppFilesCatalog : SPSiteWssAction
{
	public override string Description => "Adds the App Files Catalog to the Root Web.";

	public override void Upgrade()
	{
		SPSite site = base.Site;
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null)
		{
			SPList catalog = rootWeb.GetCatalog(SPListTemplateType.AppFilesCatalog);
			if (catalog == null)
			{
				site.Request.AddOnProvision(rootWeb.Url, 0, 8, bProvisionOnlyUnique: false);
			}
		}
	}
}
