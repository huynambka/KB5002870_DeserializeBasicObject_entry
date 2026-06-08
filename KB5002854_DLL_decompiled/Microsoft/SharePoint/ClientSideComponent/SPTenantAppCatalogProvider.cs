using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

public class SPTenantAppCatalogProvider : SPClientSideThirdPartyComponentProvider
{
	protected override bool IsSiteCollectionScoped => false;

	internal SPTenantAppCatalogProvider(SPWeb web)
		: base(web)
	{
	}

	public SPTenantAppCatalogProvider()
	{
	}

	protected override bool FeatureEnabled()
	{
		return SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(base.Web);
	}

	protected override SPList ComponentManifestList()
	{
		SPSite tenantCorporateCatalogSite = base.CorporateCatalogUtils.GetTenantCorporateCatalogSite(base.Web);
		SPList sPList = null;
		if (SPKillSwitch.IsActivated(SPClientSideThirdPartyComponentProvider.ReturnNullListInsteadOfThrowingKillSwitch, "2/23/2018", "Component manifest no longer throws, so we should throw here") || tenantCorporateCatalogSite != null)
		{
			string text = SPUrlUtility.CombineUrl(tenantCorporateCatalogSite.ServerRelativeUrl, "Lists/ComponentManifests");
			SPWeb sPWeb = tenantCorporateCatalogSite.OpenWeb(text, 512);
			sPList = sPWeb.TryGetListByUrl(text);
			if (sPList == null)
			{
				sPWeb.Dispose();
				tenantCorporateCatalogSite.Dispose();
			}
		}
		if (sPList == null)
		{
			ULS.SendTraceTag(21599492u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to retrieve the Tenant App Catalog Component Manifests List");
		}
		return sPList;
	}
}
