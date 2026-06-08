using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal sealed class SeoSettings : IDisposable
{
	internal const string SearchEnginePushURLs = "";

	internal const string BrowserTitleFieldName = "SeoBrowserTitle";

	internal const string MetaDescriptionFieldName = "SeoMetaDescription";

	internal const string KeywordsFieldName = "SeoKeywords";

	internal const string RobotsNoIndexFieldName = "RobotsNoIndex";

	internal const string ListItemIdQueryParam = "page";

	internal const string IncludeCustomMetaTagPropertyName = "seoincludecustommetatagpropertyname";

	internal const string CustomMetaTagPropertyName = "seocustommetatagpropertyname";

	internal const string EnableCanonicalLinkParametersPropertyName = "seoenablecanonicallinkparameterspropertyname";

	internal const string CanonicalLinkParameterListPropertyName = "seocanonicallinkparameterlistpropertyname";

	private const bool IncludeCustomMetaTagDefault = false;

	private const string CustomMetaTagDefault = "";

	private const string SitemapListDefault = "";

	internal const string RobotsTxtPropertyName = "xmlsitemaprobotstxtpropertyname";

	internal const string SitemapListPropertyName = "seositemaplistpropertyname";

	internal const string SitemapGeneratedPropertyName = "seositemapgeneratedpropertyname";

	private const bool EnableCanonicalLinkParametersDefaultValue = false;

	private const string CanonicalLinkParameterListDefaultValue = "";

	private const string RobotsTxtDefaultValue = "User-agent: *\r\n\r\nDisallow: /_layouts/\r\nDisallow: /_vti_bin/\r\nDisallow: /_catalogs/\r\n\r\n";

	private const bool SitemapGeneratedDefault = false;

	private bool includeCustomMetaTag;

	private string customMetaTag;

	private string publicSiteUrl;

	private SPSite site;

	internal static string CrawledPropertyPrefix = "ows_";

	internal static string CrawledPropertyCategory = "SharePoint";

	internal static bool CrawledPropertyIsNameEnum = false;

	internal static int CrawledPropertyStringType = 31;

	internal static int CrawledPropertyIntType = 23;

	internal static int CrawledPropertyBooleanType = 11;

	internal static Guid CrawledPropertyPropset => new Guid("00130329-0000-0130-c000-000000131346");

	internal string PublicSiteUrl
	{
		get
		{
			if (string.IsNullOrWhiteSpace(publicSiteUrl))
			{
				publicSiteUrl = GetPublicSiteUrl(site);
			}
			return publicSiteUrl;
		}
	}

	internal bool SitemapGenerated { get; set; }

	internal bool IncludeCustomMetaTag
	{
		get
		{
			return includeCustomMetaTag;
		}
		set
		{
			includeCustomMetaTag = value;
		}
	}

	internal string CustomMetaTag
	{
		get
		{
			return customMetaTag;
		}
		set
		{
			customMetaTag = value;
		}
	}

	internal bool CanonicalLinkParametersEnabled { get; set; }

	internal string[] CanonicalLinkParameterArray => CanonicalLinkParameters.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries);

	internal string CanonicalLinkParameters { get; set; }

	internal string RobotsTxt { get; set; }

	internal SeoSettings(SPSite site)
	{
		this.site = site;
		LoadProperties();
	}

	public static string PublicSitemapIndexUrl(SPSite site)
	{
		return GetPublicSiteUrl(site) + "/" + Sitemap.SitemapIndexFilename;
	}

	internal static string GetPublicSiteUrl(SPSite site)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if (CommonUtilities.TryGetHostHeaderUrl(site, (SPUrlZone)2, out var url))
		{
			return url;
		}
		SPSite val = new SPSite(site.ID, (SPUrlZone)2);
		try
		{
			return val.Url;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static string GeneratedDateTimeString(SPSite site)
	{
		string generatedTimeString = string.Empty;
		CommonUtilities.RunWithElevatedSite(site, allowUnsafeUpdates: true, delegate(SPSite elevatedSite)
		{
			generatedTimeString = Resources.GetFormattedString("SitemapGeneratedComment", elevatedSite.RootWeb.RegionalSettings.TimeZone.UTCToLocalTime(DateTime.UtcNow).ToString("s", CultureInfo.InvariantCulture));
		});
		return generatedTimeString;
	}

	internal SeoSettings(SPSite site, SPContext spContext)
	{
		this.site = site;
		LoadPropertiesFromCache(spContext);
	}

	private static bool LoadProperty(IDictionary properties, string propName, bool defaultValue)
	{
		if (properties.Contains(propName))
		{
			return Convert.ToBoolean(properties[propName], CultureInfo.InvariantCulture);
		}
		return defaultValue;
	}

	private static bool LoadProperty(SPPropertyBag properties, string propName, bool defaultValue)
	{
		if (((StringDictionary)(object)properties).ContainsKey(propName))
		{
			return Convert.ToBoolean(((StringDictionary)(object)properties)[propName], CultureInfo.InvariantCulture);
		}
		return defaultValue;
	}

	private static string LoadProperty(IDictionary properties, string propName, string defaultValue)
	{
		if (properties.Contains(propName))
		{
			return Convert.ToString(properties[propName], CultureInfo.InvariantCulture);
		}
		return defaultValue;
	}

	private static string LoadProperty(SPPropertyBag properties, string propName, string defaultValue)
	{
		if (((StringDictionary)(object)properties).ContainsKey(propName))
		{
			return Convert.ToString(((StringDictionary)(object)properties)[propName], CultureInfo.InvariantCulture);
		}
		return defaultValue;
	}

	private void LoadPropertiesFromCache(SPContext spContext)
	{
		try
		{
			ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
			ICachedObjectFactory ofactory = managerForContextSite.ObjectFactory;
			ICachedArea cachedArea = ofactory.RootArea;
			if (cachedArea == null)
			{
				CommonUtilities.RunWithElevatedSite(site, allowUnsafeUpdates: false, delegate(SPSite elevatedSite)
				{
					SPWeb rootWeb = elevatedSite.RootWeb;
					try
					{
						PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(rootWeb);
						cachedArea = ofactory.CreateObject(publishingWeb);
					}
					finally
					{
						((IDisposable)rootWeb)?.Dispose();
					}
				});
			}
			IncludeCustomMetaTag = LoadProperty((IDictionary)cachedArea.Properties, "seoincludecustommetatagpropertyname".ToLowerInvariant(), defaultValue: false);
			CustomMetaTag = LoadProperty((IDictionary)cachedArea.Properties, "seocustommetatagpropertyname".ToLowerInvariant(), "");
			RobotsTxt = LoadProperty((IDictionary)cachedArea.Properties, "xmlsitemaprobotstxtpropertyname".ToLowerInvariant(), "User-agent: *\r\n\r\nDisallow: /_layouts/\r\nDisallow: /_vti_bin/\r\nDisallow: /_catalogs/\r\n\r\n");
			CanonicalLinkParametersEnabled = LoadProperty((IDictionary)cachedArea.Properties, "seoenablecanonicallinkparameterspropertyname".ToLowerInvariant(), defaultValue: false);
			CanonicalLinkParameters = LoadProperty((IDictionary)cachedArea.Properties, "seocanonicallinkparameterlistpropertyname".ToLowerInvariant(), "");
			SitemapGenerated = LoadProperty((IDictionary)cachedArea.Properties, "seositemapgeneratedpropertyname".ToLowerInvariant(), defaultValue: false);
			publicSiteUrl = cachedArea.PublicSiteUrl;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(1594834u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Failed loading SeoProperties from CachedAreaUtils. Root web URL : {0}", "<PII rootWebUrl>");
		}
	}

	private void LoadProperties()
	{
		CommonUtilities.RunWithElevatedSite(site, allowUnsafeUpdates: false, delegate(SPSite elevatedSite)
		{
			SPWeb rootWeb = elevatedSite.RootWeb;
			try
			{
				IncludeCustomMetaTag = LoadProperty(rootWeb.Properties, "seoincludecustommetatagpropertyname", defaultValue: false);
				CustomMetaTag = LoadProperty(rootWeb.Properties, "seocustommetatagpropertyname", "");
				RobotsTxt = LoadProperty(rootWeb.Properties, "xmlsitemaprobotstxtpropertyname", "User-agent: *\r\n\r\nDisallow: /_layouts/\r\nDisallow: /_vti_bin/\r\nDisallow: /_catalogs/\r\n\r\n");
				CanonicalLinkParametersEnabled = LoadProperty(rootWeb.Properties, "seoenablecanonicallinkparameterspropertyname", defaultValue: false);
				CanonicalLinkParameters = LoadProperty(rootWeb.Properties, "seocanonicallinkparameterlistpropertyname", "");
				SitemapGenerated = LoadProperty(rootWeb.Properties, "seositemapgeneratedpropertyname", defaultValue: false);
			}
			finally
			{
				((IDisposable)rootWeb)?.Dispose();
			}
		});
	}

	internal void Update()
	{
		ULS.SendTraceTag(1594835u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Saving Seo features.");
		CommonUtilities.RunWithElevatedSite(site, allowUnsafeUpdates: true, delegate(SPSite elevatedSite)
		{
			SPWeb rootWeb = elevatedSite.RootWeb;
			try
			{
				((StringDictionary)(object)rootWeb.Properties)["seoincludecustommetatagpropertyname"] = Convert.ToString(IncludeCustomMetaTag, CultureInfo.InvariantCulture);
				((StringDictionary)(object)rootWeb.Properties)["seocustommetatagpropertyname"] = Convert.ToString(CustomMetaTag, CultureInfo.InvariantCulture);
				((StringDictionary)(object)rootWeb.Properties)["seoenablecanonicallinkparameterspropertyname"] = Convert.ToString(CanonicalLinkParametersEnabled, CultureInfo.InvariantCulture);
				((StringDictionary)(object)rootWeb.Properties)["seocanonicallinkparameterlistpropertyname"] = Convert.ToString(CanonicalLinkParameters, CultureInfo.InvariantCulture);
				((StringDictionary)(object)rootWeb.Properties)["xmlsitemaprobotstxtpropertyname"] = Convert.ToString(RobotsTxt, CultureInfo.InvariantCulture);
				((StringDictionary)(object)rootWeb.Properties)["seositemapgeneratedpropertyname"] = Convert.ToString(SitemapGenerated, CultureInfo.InvariantCulture);
				rootWeb.Properties.Update();
			}
			finally
			{
				((IDisposable)rootWeb)?.Dispose();
			}
		});
	}

	public void Dispose()
	{
	}
}
