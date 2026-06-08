using System;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.Likes
{
	// Token: 0x02001C88 RID: 7304
	internal static class LikesUtils
	{
		// Token: 0x060120FE RID: 73982 RVA: 0x006F3530 File Offset: 0x006F1730
		internal static bool IsPageLikesFeatureEnabled(SPSiteSubscription subscription)
		{
			Guid guid = ((subscription != null) ? subscription.Id.Id : Guid.Empty);
			return VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.SPPageLikes, guid);
		}

		// Token: 0x060120FF RID: 73983 RVA: 0x006F355E File Offset: 0x006F175E
		internal static bool AreLikesSupported(SPListItem listItem)
		{
			if (listItem == null)
			{
				throw new ArgumentNullException("listItem");
			}
			return listItem.ParentList.BaseTemplate == SPListTemplateType.WebPageLibrary && LikesUtils.IsPageLikesFeatureEnabled(listItem.Web.Site.SiteSubscription);
		}
	}
}
