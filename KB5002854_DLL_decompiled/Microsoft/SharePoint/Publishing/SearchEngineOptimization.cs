using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SearchEngineOptimization
{
	internal const string HTTPContextCanonicalUrlWithParameters = "CanonicalURLWithParameters";

	internal const string HTTPContextSeoPropBrowserTitle = "SeoPropBrowserTitle";

	internal const string HTTPContextSeoPropDescription = "SeoPropDescription";

	internal const string HTTPContextSeoPropKeywords = "SeoPropKeywords";

	internal const string ManagedPropertyBrowserTitle = "SeoBrowserTitleOWSTEXT";

	internal const string ManagedPropertyKeywords = "SeoKeywordsOWSTEXT";

	internal const string ManagedPropertyMetaDescription = "SeoMetaDescriptionOWSTEXT";

	internal const string HTTPContextIsSearchPage = "IsSearchPage";

	internal const string TaxonomySeoPropBrowserTitleKey = "_Sys_Seo_PropBrowserTitle";

	internal const string TaxonomySeoPropDescriptionKey = "_Sys_Seo_PropDescription";

	internal const string TaxonomySeoPropKeywordsKey = "_Sys_Seo_PropKeywords";

	internal const string TaxonomySeoPropSitemapPriorityKey = "_Sys_Seo_PropSitemapPriority";

	internal const string TaxonomySeoPropSitemapUpdateFrequencyKey = "_Sys_Seo_PropSitemapUpdateFrequency";

	internal const string TaxonomySeoPropSitemapRobotsNoIndexKey = "_Sys_Seo_PropSitemapNoIndex";

	internal const string HTTPContextCanonicalUrl = "CanonicalURL";

	public static bool FeatureEnabled()
	{
		return true;
	}

	internal static string GetTaxonomySeoProperty(string key)
	{
		TaxonomyNavigationContext current = TaxonomyNavigationContext.Current;
		if (current == null)
		{
			return null;
		}
		try
		{
			Term readerElevatedNavigationTermIfAuthorized = current.GetReaderElevatedNavigationTermIfAuthorized();
			if (readerElevatedNavigationTermIfAuthorized != null && readerElevatedNavigationTermIfAuthorized.LocalCustomProperties.TryGetValue(key, out var value))
			{
				return value;
			}
		}
		catch (NullReferenceException ex)
		{
			ULS.SendTraceTag(1594786u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "TaxonomyContext failed with {0}.", ex.GetType());
		}
		return null;
	}

	internal static void SetTaxonomySeoProperty(Term term, string key, string value)
	{
		term.SetLocalCustomProperty(key, value);
	}
}
