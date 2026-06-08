using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

namespace Microsoft.SharePoint.ClientSideComponent;

public class SPSiteCollectionAppCatalogProvider : SPClientSideThirdPartyComponentProvider
{
	protected override bool IsSiteCollectionScoped => true;

	internal SPSiteCollectionAppCatalogProvider(SPWeb web)
		: base(web)
	{
	}

	public SPSiteCollectionAppCatalogProvider()
	{
	}

	protected override bool FeatureEnabled()
	{
		return SPSiteCollectionCorporateCatalogAccessor.IsCorporateCatalogOn(base.Web);
	}

	protected override SPList ComponentManifestList()
	{
		return GetComponentList(base.Web.Site.RootWeb);
	}
}
