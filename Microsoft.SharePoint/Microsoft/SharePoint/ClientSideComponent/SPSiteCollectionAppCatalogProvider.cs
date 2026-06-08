using System;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001046 RID: 4166
	public class SPSiteCollectionAppCatalogProvider : SPClientSideThirdPartyComponentProvider
	{
		// Token: 0x0600A914 RID: 43284 RVA: 0x0044694C File Offset: 0x00444B4C
		internal SPSiteCollectionAppCatalogProvider(SPWeb web)
			: base(web)
		{
		}

		// Token: 0x0600A915 RID: 43285 RVA: 0x00446955 File Offset: 0x00444B55
		public SPSiteCollectionAppCatalogProvider()
		{
		}

		// Token: 0x17003349 RID: 13129
		// (get) Token: 0x0600A916 RID: 43286 RVA: 0x0044695D File Offset: 0x00444B5D
		protected override bool IsSiteCollectionScoped
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600A917 RID: 43287 RVA: 0x00446960 File Offset: 0x00444B60
		protected override bool FeatureEnabled()
		{
			return SPSiteCollectionCorporateCatalogAccessor.IsCorporateCatalogOn(base.Web, false);
		}

		// Token: 0x0600A918 RID: 43288 RVA: 0x0044696E File Offset: 0x00444B6E
		protected override SPList ComponentManifestList()
		{
			return base.GetComponentList(base.Web.Site.RootWeb);
		}
	}
}
