using System;

namespace Microsoft.SharePoint.Portal;

internal static class SocialUtility
{
	internal static bool CanUseSocialFeatures(SPContext context)
	{
		if (context == null || context.Site == null)
		{
			throw new ArgumentNullException("context");
		}
		return context.Site.WebApplication.IsUserLicensedForEntity("MySites");
	}
}
