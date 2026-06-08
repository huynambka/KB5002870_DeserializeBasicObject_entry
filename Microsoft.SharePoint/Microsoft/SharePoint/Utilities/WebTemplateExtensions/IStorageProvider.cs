using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021EC RID: 8684
	internal interface IStorageProvider
	{
		// Token: 0x060154E5 RID: 87269
		SiteScriptMetadata GetSiteScriptMetadata(Guid id);

		// Token: 0x060154E6 RID: 87270
		SiteScriptMetadata CreateSiteScript(SiteScriptCreationInfo info);

		// Token: 0x060154E7 RID: 87271
		void DeleteSiteScript(Guid id);

		// Token: 0x060154E8 RID: 87272
		SiteScriptMetadata[] GetSiteScripts();

		// Token: 0x060154E9 RID: 87273
		SiteDesignMetadata GetSiteDesignMetadata(Guid id);

		// Token: 0x060154EA RID: 87274
		SiteDesignMetadata GetDefaultSiteDesign(SPWeb web);

		// Token: 0x060154EB RID: 87275
		SiteDesignMetadata CreateSiteDesign(SiteDesignCreationInfo info);

		// Token: 0x060154EC RID: 87276
		void DeleteSiteDesign(Guid id);

		// Token: 0x060154ED RID: 87277
		SiteDesignMetadata[] GetSiteDesigns();

		// Token: 0x060154EE RID: 87278
		SiteScriptMetadata UpdateSiteScript(SiteScriptMetadata updateInfo);

		// Token: 0x060154EF RID: 87279
		SiteDesignMetadata UpdateSiteDesign(SiteDesignMetadata updateInfo);

		// Token: 0x060154F0 RID: 87280
		void GrantSiteDesignRights(Guid id, IEnumerable<string> principalNames, SiteDesignPrincipalRights grantedRights);

		// Token: 0x060154F1 RID: 87281
		void RevokeSiteDesignRights(Guid id, IEnumerable<string> principalNames);

		// Token: 0x060154F2 RID: 87282
		SiteDesignPrincipal[] GetSiteDesignRights(Guid id);

		// Token: 0x060154F3 RID: 87283
		SiteDesignMetadata[] GetFilteredSiteDesigns();
	}
}
