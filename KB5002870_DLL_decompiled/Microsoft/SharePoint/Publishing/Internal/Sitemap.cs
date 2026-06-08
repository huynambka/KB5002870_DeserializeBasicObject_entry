using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class Sitemap
{
	public const string SitemapFilename = "sitemap";

	public const string SitemapMobileFilename = "sitemap_mobile";

	public const string SitemapFileExtension = ".xml";

	public const string SitemapCompressedFileExtension = "";

	public const string SitemapTempPostfix = "_tmp";

	public const string SitemapRootElement = "urlset";

	public const string SitemapNamespace = "http://www.sitemaps.org/schemas/sitemap/0.9";

	public const string SitemapMobileAttributeNamespace = "mobile";

	public const string SitemapMobileNamespace = "http://www.google.com/schemas/sitemap-mobile/1.0";

	public const string SitemapIndexRootElement = "sitemapindex";

	public const string SitemapEntryElement = "url";

	public const string SitemapEntrySitemapElement = "sitemap";

	public const string SitemapEntryUrlElement = "loc";

	public const string SitemapEntryModifiedElement = "lastmod";

	public const string SitemapEntryMobileElement = "mobile";

	internal static string SitemapRobotsNoIndexPropName = "RobotsNoIndex";

	internal static string SitemapUrlPropName = "Path";

	internal static string SitemapLastModifiedPropName = "LastModifiedTime";

	internal static string SitemapIndexDocIdPropName = "IndexDocId";

	internal static string SitemapDocIdPropName = "DocId";

	internal static string SitemapBracketDocIdPropName = "[docid]";

	internal static string SitemapCreatedPropName = "Created";

	protected SPSite Site { get; private set; }

	protected SeoSettings SeoSettings { get; private set; }

	public static string SitemapIndexFilename => "sitemap.xml";

	public Sitemap(SPSite site, SeoSettings seoSettings)
	{
		Site = site;
		SeoSettings = seoSettings;
	}

	public bool GenerateSitemap()
	{
		SitemapCrawler sitemapCrawlerInstance = SitemapCrawlerFactory.GetSitemapCrawlerInstance(Site);
		SitemapWriter sitemapWriterInstance = SitemapWriterFactory.GetSitemapWriterInstance(Site);
		IEnumerable<SitemapEntry> resultSet = sitemapCrawlerInstance.GetResultSet();
		foreach (SitemapEntry item in resultSet)
		{
			if (string.IsNullOrWhiteSpace(item.Url))
			{
				ULS.SendTraceWithCallStackTag(2404672u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Sitemap entry dropped due to empty URL, modified: '{0}'", item.LastModified);
			}
			else if (item.RobotsNoIndex)
			{
				ULS.SendTraceWithCallStackTag(6670488u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Sitemap entry dropped due to RobotsNoIndex set to true: '{0}'", "<PII entry.Url>");
			}
			else
			{
				sitemapWriterInstance.WriteEntry(item);
			}
		}
		sitemapWriterInstance.Close();
		SeoSettings.SitemapGenerated = true;
		SeoSettings.Update();
		return true;
	}

	internal static bool TryEncodeUrl(ref string url)
	{
		try
		{
			CommonUtilities.ConfirmNotNull(url, "url");
			UriBuilder uriBuilder = new UriBuilder(url);
			uriBuilder.Host = new IdnMapping().GetAscii(uriBuilder.Host);
			url = uriBuilder.ToString();
			return true;
		}
		catch (UriFormatException ex)
		{
			ULS.SendTraceWithCallStackTag(2426757u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Failed encoding due to UriFormatException, Url: '{0}', exception : '{1}'", "<PII url>", ex.GetType());
			return false;
		}
		catch (ArgumentException ex2)
		{
			ULS.SendTraceWithCallStackTag(2426758u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Failed encoding due to ArgumentException, Url: '{0}', exception : '{1}'", "<PII url>", ex2.GetType());
			return false;
		}
	}
}
