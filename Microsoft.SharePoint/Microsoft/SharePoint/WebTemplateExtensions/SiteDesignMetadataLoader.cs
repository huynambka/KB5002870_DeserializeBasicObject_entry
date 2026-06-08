using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;

namespace Microsoft.SharePoint.WebTemplateExtensions
{
	// Token: 0x020038F7 RID: 14583
	internal class SiteDesignMetadataLoader
	{
		// Token: 0x06021C41 RID: 138305 RVA: 0x00BC6F45 File Offset: 0x00BC5145
		internal SiteDesignMetadataLoader(Guid siteDesignId)
		{
			this._siteDesignId = siteDesignId;
			this._useSiteDesignId = true;
		}

		// Token: 0x06021C42 RID: 138306 RVA: 0x00BC6F5B File Offset: 0x00BC515B
		internal SiteDesignMetadataLoader(SiteDesignMetadata siteDesignMetadata)
		{
			this._siteDesignMetadata = siteDesignMetadata;
			this._useSiteDesignId = false;
		}

		// Token: 0x06021C43 RID: 138307 RVA: 0x00BC6F74 File Offset: 0x00BC5174
		internal SiteDesignMetadata LoadSiteDesignMetadata(IStorageProvider storageProvider)
		{
			if (this._useSiteDesignId)
			{
				ULS.SendTraceTag(24446984U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SiteDesignMetadataLoader: Load using siteDesign id");
				return storageProvider.GetSiteDesignMetadata(this._siteDesignId);
			}
			ULS.SendTraceTag(24446985U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SiteDesignMetadataLoader: Load using web template");
			return this._siteDesignMetadata;
		}

		// Token: 0x0401B252 RID: 111186
		private Guid _siteDesignId;

		// Token: 0x0401B253 RID: 111187
		private SiteDesignMetadata _siteDesignMetadata;

		// Token: 0x0401B254 RID: 111188
		private bool _useSiteDesignId;
	}
}
