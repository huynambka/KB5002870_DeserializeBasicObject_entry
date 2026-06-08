using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SmallBusinessWebsiteFeature
{
	private const string SmallBusinessWebsiteHideSiteSearchBoxId = "SmallBusinessWebsiteHideSiteSearchBox";

	private const string AlternateCssPostFixConvention = "-alternate";

	internal const string MobileChannelAlias = "FallbackMobile";

	private const string MobileMasterPagePostFixConvention = "-mobile";

	internal const string PublicSitesUpgraderPropertyBagKey = "_PublicSitesUpgraderExecutedUpgrades";

	internal const string PublicSitesFileSharingUpgraderGuid = "{4073AF15-779F-4195-A359-E25FF25A4DE1}";

	internal static string SearchResultsPagePhysicalUrl = "searchresults.aspx";

	internal static string SearchResultsPageFriendlyUrl = "searchresults";

	internal static string BlogPageListViewWebPartId = "BlogPagesListViewWebPart";

	internal static string BlogPageNameUppercase = "BLOG.ASPX";

	internal static string PostPageNameUppercase = "POST.ASPX";

	internal static string PostsPageNameUppercase = "POSTS.ASPX";

	internal static string ArchivesPageNameUppercase = "ARCHIVES.ASPX";

	internal static List<string> BlockedRegions = new List<string>
	{
		"AR", "AM", "AZ", "CN", "HK", "IN", "IL", "KR", "MO", "MA",
		"PK", "RS", "VE"
	};

	internal static readonly SPBasePermissions PublicSitesAnonymousRightsMask = (SPBasePermissions)68719673441L;

	internal static readonly SPBasePermissions PublicSitesOriginalAnonymousRightsMask = (SPBasePermissions)68719673409L;

	internal static bool HideSiteSearchBox
	{
		get
		{
			return ReadFromPropertyBag();
		}
		set
		{
			SPSite site = SPContext.Current.Site;
			CommonUtilities.SetBooleanProperty(site.RootWeb.AllProperties, "SmallBusinessWebsiteHideSiteSearchBox", value);
			site.RootWeb.Update();
		}
	}

	internal static bool IsSmallBusinessWebsite(this SPSite site)
	{
		return site.Features[FeatureIds.SmallBusinessWebsite] != null;
	}

	internal static string GetSmallBusinessCurrentlyAppliedPackageUrl(this SPSite site, DesignPackageInfo info)
	{
		if (!info.IsPackageAppliedInSmallBusinessWebsite(site))
		{
			return site.RootWeb.GetCatalog((SPListTemplateType)116).RootFolder.ServerRelativeUrl;
		}
		return DesignPackageUtilities.GetMasterPageGalleryPackageFolder(site.RootWeb, info).ServerRelativeUrl;
	}

	private static bool ReadFromPropertyBag()
	{
		Hashtable hashtable = null;
		if (HttpContext.Current != null && HttpContext.Current.Request != null && !HttpContext.Current.Request.IsAuthenticated)
		{
			ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
			hashtable = managerForContextSite.ObjectFactory.RootArea.Properties;
		}
		else
		{
			hashtable = SPContext.Current.Site.RootWeb.AllProperties;
		}
		return ReadFromPropertyBag(hashtable);
	}

	private static bool ReadFromPropertyBag(Hashtable siteProperties)
	{
		CommonUtilities.ConfirmNotNull(siteProperties, "siteProperties");
		return CommonUtilities.GetBooleanProperty(siteProperties, "SmallBusinessWebsiteHideSiteSearchBox", defaultValue: false);
	}

	internal static string GetVersionedFileUrl(string url)
	{
		url = string.Format(CultureInfo.InvariantCulture, "{0}?ver={1}", new object[2]
		{
			url,
			HttpUtility.UrlEncode(Guid.NewGuid().ToString())
		});
		Uri uri = new Uri(url, UriKind.Relative);
		return uri.ToString();
	}

	internal static bool TryGetFile(this SPWeb web, string url, out SPFile file)
	{
		try
		{
			file = web.GetFile(url);
			if (file != null)
			{
				return file.Exists;
			}
		}
		catch
		{
			file = null;
			return false;
		}
		return false;
	}

	private static string GetAlternateUrl(string masterUrl, bool useLocale, string postFix, string extension)
	{
		return masterUrl.Substring(0, checked(masterUrl.LastIndexOf('/') + 1)) + (useLocale ? (Thread.CurrentThread.CurrentUICulture.Name + "/") : string.Empty) + Path.GetFileNameWithoutExtension(masterUrl) + postFix + extension;
	}

	internal static string GetAlternateCssUrl(string masterUrl)
	{
		return GetAlternateUrl(masterUrl, useLocale: true, "-alternate", ".css");
	}

	internal static string GetAlternateCssUrl(this SPWeb web)
	{
		return GetAlternateCssUrl(web.CustomMasterUrl);
	}

	internal static bool TryGetAlternateCssFile(this SPWeb web, string masterUrl, out SPFile file)
	{
		return web.TryGetFile(GetAlternateCssUrl(masterUrl), out file);
	}

	internal static bool TryGetAlternateCssFile(this SPWeb web, out SPFile file)
	{
		return web.TryGetAlternateCssFile(web.CustomMasterUrl, out file);
	}

	internal static string GetMobileMasterPageUrl(string masterUrl)
	{
		return GetAlternateUrl(masterUrl, useLocale: false, "-mobile", ".master");
	}

	internal static bool TryGetMobileMasterPage(this SPWeb web, string masterUrl, out SPFile file)
	{
		return web.TryGetFile(GetMobileMasterPageUrl(masterUrl), out file);
	}

	internal static bool TryGetMobileMasterPage(this SPWeb web, out SPFile file)
	{
		return web.TryGetAlternateCssFile(web.CustomMasterUrl, out file);
	}

	internal static IEnumerable<string> GetFilteredPageLayouts(SPSite site, IEnumerable<string> layoutUrls)
	{
		DesignPackageInfo currentlyAppliedPackage = DesignPackageUtilities.GetCurrentlyAppliedPackage(site);
		string currentlyAppliedPackageUrl = site.GetSmallBusinessCurrentlyAppliedPackageUrl(currentlyAppliedPackage);
		if (currentlyAppliedPackage.IsPackageAppliedInSmallBusinessWebsite(site))
		{
			return layoutUrls.Where((string url) => DesignPackageUtilities.IsAssetPartOfCurrentPackageOrSharepointPackage(url, currentlyAppliedPackageUrl));
		}
		return layoutUrls.Where((string url) => !DesignPackageUtilities.IsAssetPartOfInstalledDesigns(url));
	}

	internal static bool IsGeospatialPlatformBlocked(string currentCulture, SPLanguageCollection acceptLanguages)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		string regionFromCultureInfo = GetRegionFromCultureInfo(currentCulture);
		if (BlockedRegions.Contains(regionFromCultureInfo.ToUpperInvariant()))
		{
			return true;
		}
		foreach (SPLanguage item in (SPBaseCollection)acceptLanguages)
		{
			SPLanguage val = item;
			if (!val.LanguageTag.ToUpperInvariant().Equals(currentCulture.ToUpperInvariant(), StringComparison.OrdinalIgnoreCase))
			{
				regionFromCultureInfo = GetRegionFromCultureInfo(val.LanguageTag);
				if (BlockedRegions.Contains(regionFromCultureInfo.ToUpperInvariant()))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static string GetRegionFromCultureInfo(string cultureInfo)
	{
		if (cultureInfo.Split('-').Length <= 1)
		{
			return cultureInfo;
		}
		return cultureInfo.Substring(checked(cultureInfo.LastIndexOf('-') + 1));
	}
}
