using System;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Likes;

internal static class LikesUtils
{
	internal static bool IsPageLikesFeatureEnabled(SPSiteSubscription subscription)
	{
		Guid subscriptionId = subscription?.Id.Id ?? Guid.Empty;
		return VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.SPPageLikes, subscriptionId);
	}

	internal static bool AreLikesSupported(SPListItem listItem)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		if (listItem.ParentList.BaseTemplate == SPListTemplateType.WebPageLibrary)
		{
			return IsPageLikesFeatureEnabled(listItem.Web.Site.SiteSubscription);
		}
		return false;
	}
}
