using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001053 RID: 4179
	public class SPTenantAppCatalogProvider : SPClientSideThirdPartyComponentProvider
	{
		// Token: 0x0600A954 RID: 43348 RVA: 0x00446EAE File Offset: 0x004450AE
		internal SPTenantAppCatalogProvider(SPWeb web)
			: base(web)
		{
		}

		// Token: 0x0600A955 RID: 43349 RVA: 0x00446EB7 File Offset: 0x004450B7
		public SPTenantAppCatalogProvider()
		{
		}

		// Token: 0x1700335C RID: 13148
		// (get) Token: 0x0600A956 RID: 43350 RVA: 0x00446EBF File Offset: 0x004450BF
		protected override bool IsSiteCollectionScoped
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600A957 RID: 43351 RVA: 0x00446EC2 File Offset: 0x004450C2
		protected override bool FeatureEnabled()
		{
			return SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(base.Web);
		}

		// Token: 0x0600A958 RID: 43352 RVA: 0x00446ED0 File Offset: 0x004450D0
		protected override SPList ComponentManifestList()
		{
			SPSite tenantCorporateCatalogSite = base.CorporateCatalogUtils.GetTenantCorporateCatalogSite(base.Web);
			SPList splist = null;
			if (SPKillSwitch.IsActivated(SPClientSideThirdPartyComponentProvider.ReturnNullListInsteadOfThrowingKillSwitch, "2/23/2018", "Component manifest no longer throws, so we should throw here") || tenantCorporateCatalogSite != null)
			{
				string text = SPUrlUtility.CombineUrl(tenantCorporateCatalogSite.ServerRelativeUrl, "Lists/ComponentManifests");
				SPWeb spweb = tenantCorporateCatalogSite.OpenWeb(text, 512);
				splist = spweb.TryGetListByUrl(text);
				if (splist == null)
				{
					spweb.Dispose();
					tenantCorporateCatalogSite.Dispose();
				}
			}
			if (splist == null)
			{
				ULS.SendTraceTag(21599492U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to retrieve the Tenant App Catalog Component Manifests List");
			}
			return splist;
		}
	}
}
