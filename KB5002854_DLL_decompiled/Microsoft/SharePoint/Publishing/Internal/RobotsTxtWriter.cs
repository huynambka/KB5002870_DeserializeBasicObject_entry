using System;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class RobotsTxtWriter
{
	private const string robotsTxtFileName = "robots.txt";

	private SPSite spSite;

	private SeoSettings seoSettings;

	private string RobotsTxtFilename => spSite.Url + "/robots.txt";

	private string SitemapFileString
	{
		get
		{
			string url = CommonUtilities.ConcatUrls(SeoSettings.GetPublicSiteUrl(spSite), Sitemap.SitemapIndexFilename);
			if (!Sitemap.TryEncodeUrl(ref url))
			{
				ULS.SendTraceTag(2426756u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Failed to encode sitemap url in robots.txt: '{0}'", "<PII url>");
				return string.Empty;
			}
			return "\n\nSitemap: " + url;
		}
	}

	public bool SitemapGenerated { get; set; }

	public RobotsTxtWriter(SPSite site)
	{
		spSite = site;
		seoSettings = SeoSettingsFactory.CreateSeoSettings(spSite);
		SitemapGenerated = seoSettings.SitemapGenerated;
	}

	public void WriteRobotsTxt()
	{
		try
		{
			SPFolder rootFolder = spSite.RootWeb.RootFolder;
			string robotsTxt = seoSettings.RobotsTxt;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(robotsTxt);
			if (SitemapGenerated && !robotsTxt.Contains(SitemapFileString))
			{
				stringBuilder.Append(SitemapFileString);
			}
			stringBuilder.Append("\n");
			rootFolder.Files.Add(RobotsTxtFilename, new UTF8Encoding().GetBytes(stringBuilder.ToString()), true);
			rootFolder.Update();
			ULS.SendTraceWithCallStackTag(2369099u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "RobotsTxtWriter.WriteRobotsTxt(): Completed writing Robots.txt file: '{0}'", "<PII this.RobotsTxtFilename>");
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(1594785u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "RobotsTxtWriter.WriteRobotsTxt(): Failed writing Robots.txt file: '{0}'", ex.GetType());
		}
	}
}
