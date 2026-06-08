using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EF0 RID: 7920
	internal class SitePagesUtility
	{
		// Token: 0x06013A47 RID: 80455 RVA: 0x0079ED9B File Offset: 0x0079CF9B
		private static bool SitePagesEnabled(SPContext ctx)
		{
			return SitePagesUtility.SitePagesEnabled(ctx.Web);
		}

		// Token: 0x06013A48 RID: 80456 RVA: 0x0079EDA8 File Offset: 0x0079CFA8
		internal static bool SitePagesEnabled(SPWeb web)
		{
			web.SiteSubscriptionSettingsCache.EnsureCache();
			return (web.Site.SiteSubscription == null || web.SiteSubscriptionSettingsCache.SitePagesEnabled) && web.Features[FeatureIds.SitePages] != null;
		}

		// Token: 0x06013A49 RID: 80457 RVA: 0x0079EDE8 File Offset: 0x0079CFE8
		internal static int SitePagesFeatureVersion(SPWeb web)
		{
			int num = 0;
			if (!SPKillSwitch.IsActivated(new Guid("8F30A412-4F00-4716-B81E-868D52082C8F"), "03/12/2018", "SitePagesFeatureVersion"))
			{
				Version version = (SitePagesUtility.SitePagesEnabled(web) ? web.Features[FeatureIds.SitePages].Version : null);
				if (version != null)
				{
					num = version.Build;
				}
			}
			return num;
		}

		// Token: 0x0400CCC1 RID: 52417
		private static readonly string createPageUrl = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "CreateSitePage.aspx");

		// Token: 0x0400CCC2 RID: 52418
		internal static readonly ConditionalTrimmedLinkData AddAPage = new ConditionalTrimmedLinkData("SuiteMenu_zz8_MenuItemAddPage", "siteactions_addpage15", SitePagesUtility.createPageUrl, 200, 220, PermissionContext.CurrentSite, SPBasePermissions.AddListItems, new ConditionalTrimmedLinkData.isEnabledDelegate(SitePagesUtility.SitePagesEnabled));
	}
}
