using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal class SitePagesUtility
{
	private static readonly string createPageUrl = SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "CreateSitePage.aspx");

	internal static readonly ConditionalTrimmedLinkData AddAPage = new ConditionalTrimmedLinkData("SuiteMenu_zz8_MenuItemAddPage", "siteactions_addpage15", createPageUrl, 200, 220, PermissionContext.CurrentSite, SPBasePermissions.AddListItems, SitePagesEnabled);

	private static bool SitePagesEnabled(SPContext ctx)
	{
		return SitePagesEnabled(ctx.Web);
	}

	internal static bool SitePagesEnabled(SPWeb web)
	{
		web.SiteSubscriptionSettingsCache.EnsureCache();
		if (web.Site.SiteSubscription == null || web.SiteSubscriptionSettingsCache.SitePagesEnabled)
		{
			return web.Features[FeatureIds.SitePages] != null;
		}
		return false;
	}

	internal static int SitePagesFeatureVersion(SPWeb web)
	{
		int result = 0;
		if (!SPKillSwitch.IsActivated(new Guid("8F30A412-4F00-4716-B81E-868D52082C8F"), "03/12/2018", "SitePagesFeatureVersion"))
		{
			Version version = (SitePagesEnabled(web) ? web.Features[FeatureIds.SitePages].Version : null);
			if (version != null)
			{
				result = version.Build;
			}
		}
		return result;
	}
}
