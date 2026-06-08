using System;
using System.Web;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DFB RID: 7675
	internal static class SPResourceTallyTypeExtensions
	{
		// Token: 0x06012F1E RID: 77598 RVA: 0x007492D4 File Offset: 0x007474D4
		internal static string GetCurrentIdentity(this SPResourceTallyType tallyType)
		{
			HttpContext httpContext = HttpContext.Current;
			switch (tallyType)
			{
			case SPResourceTallyType.User:
			case SPResourceTallyType.User2:
				return SPUserResourceTallyCache.GetIdentityFromContext(httpContext);
			case SPResourceTallyType.Application:
			case SPResourceTallyType.Workflow:
				return SPAppResourceTallyCache.GetIdentityFromContext(httpContext);
			case SPResourceTallyType.Anonymous:
				return SPAnonymousResourceTallyCache.GetIdentityFromContext(httpContext);
			case SPResourceTallyType.Site:
				return SPSiteResourceTallyCache.GetIdentityFromContext(httpContext);
			case SPResourceTallyType.SiteSubscription:
				return SPSiteSubscriptionResourceTallyCache.GetIdentityFromContext(httpContext);
			case SPResourceTallyType.SiteNGSC:
				return SPSiteNGSCResourceTallyCache.GetIdentityFromContext(httpContext);
			}
			return null;
		}
	}
}
