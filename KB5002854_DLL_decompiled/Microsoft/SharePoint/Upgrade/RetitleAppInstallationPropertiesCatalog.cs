using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.29.0")]
internal class RetitleAppInstallationPropertiesCatalog : SPSiteWssAction
{
	public override string Description => "Updates the App Installation Properties Catalog to have a non-empty title.";

	public override void Upgrade()
	{
		SPSite site = base.Site;
		SPList catalog = site.GetCatalog(SPListTemplateType.AppDataCatalog);
		SPWeb rootWeb = site.RootWeb;
		using (new ThreadCultureScope(rootWeb))
		{
			catalog.Title = "appdata";
		}
		catalog.Update();
	}
}
