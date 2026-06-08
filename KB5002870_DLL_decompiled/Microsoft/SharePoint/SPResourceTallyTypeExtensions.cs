using System.Web;

namespace Microsoft.SharePoint;

internal static class SPResourceTallyTypeExtensions
{
	internal static string GetCurrentIdentity(this SPResourceTallyType tallyType)
	{
		HttpContext current = HttpContext.Current;
		switch (tallyType)
		{
		case SPResourceTallyType.User:
		case SPResourceTallyType.User2:
			return SPUserResourceTallyCache.GetIdentityFromContext(current);
		case SPResourceTallyType.Application:
		case SPResourceTallyType.Workflow:
			return SPAppResourceTallyCache.GetIdentityFromContext(current);
		case SPResourceTallyType.Anonymous:
			return SPAnonymousResourceTallyCache.GetIdentityFromContext(current);
		case SPResourceTallyType.Site:
			return SPSiteResourceTallyCache.GetIdentityFromContext(current);
		case SPResourceTallyType.SiteSubscription:
			return SPSiteSubscriptionResourceTallyCache.GetIdentityFromContext(current);
		case SPResourceTallyType.SiteNGSC:
			return SPSiteNGSCResourceTallyCache.GetIdentityFromContext(current);
		default:
			return null;
		}
	}
}
