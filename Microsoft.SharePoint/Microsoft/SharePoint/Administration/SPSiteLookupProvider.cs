using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000647 RID: 1607
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPSiteLookupProvider
	{
		// Token: 0x06003FB9 RID: 16313
		public abstract SPSiteLookupInfo LookupSite(SPWebApplication application, string sitePath);

		// Token: 0x06003FBA RID: 16314
		public abstract SPSiteLookupInfo LookupSite(Guid siteId);

		// Token: 0x06003FBB RID: 16315
		public abstract SPSiteMultiUrlLookupInfo LookupHostHeaderSiteInfo(string hostHeaderSiteName);

		// Token: 0x06003FBC RID: 16316
		internal abstract SPSiteMultiUrlLookupInfo LookupAppSiteDomainPrefixSiteIdAndZone(string appSiteDomainPrefix, SPHostHeaderSiteUriScheme scheme);

		// Token: 0x06003FBD RID: 16317
		public abstract int AddSite(SPSiteLookupInfo info);

		// Token: 0x06003FBE RID: 16318
		public abstract bool RemoveSite(Guid siteId);

		// Token: 0x06003FBF RID: 16319
		public abstract void RenameHostHeaderSite(Guid siteId, Uri newHostHeaderSiteUri);

		// Token: 0x06003FC0 RID: 16320
		public abstract void RenamePathBasedSite(Guid siteId, Uri newUri);

		// Token: 0x06003FC1 RID: 16321
		public abstract bool SiteExists(Guid id);

		// Token: 0x06003FC2 RID: 16322
		public abstract void SetSiteSubscription(Guid siteId, Guid siteSubscriptionId);

		// Token: 0x06003FC3 RID: 16323
		public abstract IList<string> GetSiteNames(SPWebApplication application);

		// Token: 0x06003FC4 RID: 16324
		public abstract IList<string> GetSiteNames(SPContentDatabase database);
	}
}
